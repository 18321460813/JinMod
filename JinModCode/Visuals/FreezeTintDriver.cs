using Godot;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Visuals;

/// <summary>
/// 敌人身上的「冰寒 / 冻结」视觉反馈：
///
///   冰寒 &gt; 0（还没冻结）：变色（较淡），**动作照常播放**。
///   冻结 &gt; 0            ：变色（更浓）+ 定格在冻结那一刻。
///   冻结期间受击          ：不播受击动作（时间轴被按住）；屏幕震动等全局效果照旧。
///   死亡 / 状态消失        ：退出，恢复原材质与时间轴。
///
/// 颜色原理：拿像素亮度（luma）当锚点，把颜色往一个**同亮度**的冷蓝色上混：
///   cool = cool_tint * (luma / luma(cool_tint)) ；rgb = mix(rgb, cool, strength)
/// 两个同亮度颜色做线性混合，亮度不变，所以是「去饱和 + 偏蓝」而不是「提亮」。
///
/// 定格原理：记住当前动画名与进度，把 AnimationState 与当前 track 的 TimeScale 置 0；
/// 每帧检查，游戏若切了动画（受击等）就按回记录的那一帧。
/// </summary>
public partial class FreezeTintDriver : Node
{
    /// <summary>冻结时的上色强度（0 = 原样，1 = 完全冷蓝）。</summary>
    private const float FreezeStrength = 0.80f;

    /// <summary>只有冰寒、还没冻结时的上色强度。</summary>
    private const float ChillStrength = 0.80f;

    /// <summary>目标冷色（会被换算到与原像素同亮度）。</summary>
    private static readonly Color CoolTint = new(0.72f, 0.86f, 1.0f);

    // 写法照抄游戏自带的 shaders/hsv.gdshader：vertex 里存 modulate，fragment 末尾乘回去，
    // 这样 Spine 网格不会丢掉染色。
    private const string ShaderCode = @"
shader_type canvas_item;

uniform float strength : hint_range(0.0, 1.0) = 0.75;
uniform vec3 cool_tint = vec3(0.72, 0.86, 1.0);

const vec3 LUMA_WEIGHTS = vec3(0.299, 0.587, 0.114);

varying vec4 modulate_color;

void vertex() {
    modulate_color = COLOR;
}

void fragment() {
    vec4 col = texture(TEXTURE, UV);

    float luma = dot(col.rgb, LUMA_WEIGHTS);
    float tint_luma = dot(cool_tint, LUMA_WEIGHTS);

    vec3 cool = cool_tint * (luma / max(tint_luma, 0.0001));

    col.rgb = mix(col.rgb, cool, strength);

    COLOR = col;
    COLOR *= modulate_color;
}
";

    public Creature? Creature;
    public NCreatureVisuals? Visuals;

    private static Shader? _shader;

    private bool _tintActive;
    private float _strength = -1f;
    private ShaderMaterial? _material;
    private MegaSprite? _spineBody;
    private Material? _prevSpineMaterial;
    private readonly List<(Node node, Material? prev)> _sprites = new();

    private bool _holdActive;
    private SpineAnimationAccess _anim;
    private MegaAnimationState? _animState;
    private string? _holdAnim;
    private float _holdTime;

    public override void _Process(double delta)
    {
        if (Creature == null || Visuals == null) return;
        if (!IsInstanceValid(Visuals)) return;

        bool chilled;
        bool frozen;
        bool dead;
        try
        {
            chilled = Creature.GetPowerAmount<ChillPower>() > 0;
            frozen = Creature.GetPowerAmount<FreezePower>() > 0;
            dead = Creature.IsDead;
        }
        catch
        {
            return;
        }

        bool wantTint = !dead && (frozen || chilled);
        bool wantHold = !dead && frozen;

        if (wantTint)
        {
            float want = frozen ? FreezeStrength : ChillStrength;

            if (!_tintActive)
            {
                if (TryTint(want)) _tintActive = true;
            }
            else if (!Mathf.IsEqualApprox(want, _strength))
            {
                // 冰寒 → 冻结（或反过来）：只调浓度，不重挂材质
                _material?.SetShaderParameter("strength", want);
                _strength = want;
            }
        }
        else if (_tintActive)
        {
            RevertTint();
        }

        if (wantHold)
        {
            if (!_holdActive && TryHold()) _holdActive = true;
            if (_holdActive) HoldFrozenPose();
        }
        else if (_holdActive)
        {
            ReleaseHold();
        }
    }

    public override void _ExitTree()
    {
        RevertTint();
        ReleaseHold();
    }

    private static Shader GetShader() => _shader ??= new Shader { Code = ShaderCode };

    /// <summary>
    /// 启动时预热：让着色器提前编译（避免第一次变色时卡一下），
    /// 并把编译结果写进日志——编译失败时 uniform 列表会是空的。
    /// </summary>
    public static void Warmup()
    {
        try
        {
            Shader shader = GetShader();
            int uniforms = shader.GetShaderUniformList().Count;
            if (uniforms <= 0)
            {
                MainFile.Logger.Error("[JinMod] 冰寒/冻结染色着色器编译失败（uniform 列表为空）");
            }
            else
            {
                MainFile.Logger.Info($"[JinMod] 冰寒/冻结染色着色器已编译（uniform {uniforms} 个）");
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 冰寒/冻结染色着色器预热失败：{e.Message}");
        }
    }

    private static ShaderMaterial CreateMaterial(float strength)
    {
        var mat = new ShaderMaterial { Shader = GetShader() };
        mat.SetShaderParameter("strength", strength);
        mat.SetShaderParameter("cool_tint", new Vector3(CoolTint.R, CoolTint.G, CoolTint.B));
        return mat;
    }

    /// <summary>挂材质。返回 false 表示暂时没有可上色的节点（Spine 还没加载完），下一帧再试。</summary>
    private bool TryTint(float strength)
    {
        if (Visuals == null) return false;

        _material = CreateMaterial(strength);
        _strength = strength;

        var spine = Visuals.SpineBody;
        if (spine != null)
        {
            _prevSpineMaterial = spine.GetNormalMaterial();
            spine.SetNormalMaterial(_material);
            _spineBody = spine;
            return true;
        }

        _sprites.Clear();
        CollectSprites(Visuals, _material);
        return _sprites.Count > 0;
    }

    private void CollectSprites(Node parent, Material mat)
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is Sprite2D sprite)
            {
                _sprites.Add((sprite, sprite.Material));
                sprite.Material = mat;
            }

            CollectSprites(child, mat);
        }
    }

    private void RevertTint()
    {
        try
        {
            if (_spineBody != null && _material != null)
            {
                if (_prevSpineMaterial != null)
                {
                    _spineBody.SetNormalMaterial(_prevSpineMaterial);
                }
                else
                {
                    // 原本没有材质：强度归零，视觉上等于原样（避免残留染色）
                    _material.SetShaderParameter("strength", 0f);
                }
            }
        }
        catch
        {
            // 怪物可能已经被释放，忽略
        }

        foreach ((Node node, Material? prev) in _sprites)
        {
            if (node is CanvasItem ci && IsInstanceValid(ci)) ci.Material = prev;
        }

        _sprites.Clear();
        _spineBody = null;
        _material = null;
        _prevSpineMaterial = null;
        _tintActive = false;
        _strength = -1f;
    }

    /// <summary>定格：记录当前动画与进度，然后把时间轴停住。返回 false 表示 Spine 还没就绪。</summary>
    private bool TryHold()
    {
        if (Visuals == null) return false;

        _anim = Visuals.SpineAnimation;
        if (!_anim.IsValid) return false;

        try
        {
            _animState = _anim.GetAnimationState();
        }
        catch
        {
            return false;   // skeleton 还没初始化完，下一帧再试
        }

        _holdAnim = _anim.GetCurrentAnimationName();
        _holdTime = 0f;
        using (MegaTrackEntry? track = _anim.GetCurrentTrack())
        {
            if (track != null) _holdTime = track.GetTrackTime();
        }

        _anim.SetTimeScale(0f);
        _animState?.SetTimeScale(0f);
        using (MegaTrackEntry? track = _anim.GetCurrentTrack())
        {
            track?.SetTimeScale(0f);
        }

        return true;
    }

    /// <summary>定格期间每帧把动作按回记录的那一帧（游戏切动画时会被顶回来）。</summary>
    private void HoldFrozenPose()
    {
        if (!_anim.IsValid || _holdAnim == null) return;

        string? current = _anim.GetCurrentAnimationName();
        if (current != _holdAnim)
        {
            _anim.SetAnimation(_holdAnim, loop: true);
            using (MegaTrackEntry? track = _anim.GetCurrentTrack())
            {
                track?.SetTrackTime(_holdTime);
            }
        }

        _anim.SetTimeScale(0f);
        _animState?.SetTimeScale(0f);
        using (MegaTrackEntry? track = _anim.GetCurrentTrack())
        {
            track?.SetTimeScale(0f);
        }
    }

    /// <summary>放开时间轴（死亡动画/待机动画才能继续）。</summary>
    private void ReleaseHold()
    {
        try
        {
            if (_anim.IsValid)
            {
                _anim.SetTimeScale(1f);
                _animState?.SetTimeScale(1f);
                using (MegaTrackEntry? track = _anim.GetCurrentTrack())
                {
                    track?.SetTimeScale(1f);
                }
            }
        }
        catch
        {
            // 节点可能已被释放，忽略
        }

        _animState = null;
        _holdAnim = null;
        _holdTime = 0f;
        _holdActive = false;
    }
}
