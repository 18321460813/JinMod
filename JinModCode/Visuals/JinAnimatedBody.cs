using MegaCrit.Sts2.Core.Combat;
using System.Text.Json;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace JinMod.JinModCode.Visuals;

/// <summary>
/// 战斗中的琴恩立绘。
/// 动作：待机 / 整理手套 / 站姿防御 / 蹲姿防御 / 受击。
/// 防御与受击由「血量 / 格挡变化」触发：掉血 = 受击，只掉格挡 = 防御（随机站姿或蹲姿）。
/// </summary>
public partial class JinAnimatedBody : Node2D
{
    private const string FrameDir = "res://JinMod/images/charui/anim/";
    private const int FramesPerAnim = 10;

    private static readonly Dictionary<string, int> FrameCounts = new()
    {
        ["idle"] = 10, ["glove"] = 10, ["guard"] = 6, ["crouch"] = 6, ["hit"] = 6,
        ["victory"] = 9, ["overload"] = 11, ["attack"] = 6, ["death"] = 13,
        ["ice_fang_blade"] = 27,
        ["ice_fang_blade_od"] = 52,
        ["void_snowstorm"] = 8,
        ["void_snowstorm_parry"] = 3,
        ["void_snowstorm_dash"] = 24,
        ["void_snowstorm_end"] = 13,
    };

    private static readonly string[] OneShots =
    [
        "glove", "guard", "crouch", "hit", "victory", "overload", "attack", "death",
        "ice_fang_blade", "ice_fang_blade_od",
        "void_snowstorm", "void_snowstorm_parry", "void_snowstorm_dash", "void_snowstorm_end",
    ];
    private static readonly string[] Guards = ["guard", "crouch"];

    /// <summary>当前场景中的立绘实例（调试指令用）。</summary>
    public static JinAnimatedBody? Active { get; private set; }

    private AnimatedSprite2D _sprite = null!;
    private JinVisualSettings _cfg = new();
    private double _idleTime;
    private Vector2 _baseOffset;
    private float _baseScale = 1f;
    private bool _dead;

    /// <summary>播完停在最后一帧、不回待机（当身架势用）。</summary>
    private bool _holdOnFinish;

    /// <summary>立绘的原位，跨屏跑位要回到这里。</summary>
    private Vector2 _homePos;

    private readonly Dictionary<string, float[]> _deltas = [];
    private int _lastFrame = -1;
    private int _lastHp = -1;
    private int _lastBlock = -1;

    /// <summary>每个动作自己的画布高度（见 anims.json 的 canvas 字段）。默认动作没有记录，用基准画布。</summary>
    private readonly Dictionary<string, float> _animCanvasH = [];

    /// <summary>每个动作自己的画布宽度（见 anims.json 的 canvas 字段）。</summary>
    private readonly Dictionary<string, float> _animCanvasW = [];

    /// <summary>每个动作显式指定的竖直修正（见 anims.json 的 y_offset）。</summary>
    private readonly Dictionary<string, float> _animYOffset = [];

    private float _baseCanvasH;
    private float _baseCanvasW;

    public float TargetHeight { get; set; } = 320f;
    public Creature? Entity { get; set; }

    public override void _Ready()
    {
        _cfg = JinVisualSettings.Load();
        LoadOffsets();
        LoadAnimMeta();

        SpriteFrames? frames = BuildFrames();
        if (frames == null)
        {
            MainFile.Logger.Warn("[JinMod] 找不到动画帧，跳过自定义立绘");
            return;
        }

        _sprite = new AnimatedSprite2D
        {
            Name = "JinSprite",
            SpriteFrames = frames,
            Centered = false,
            FlipH = _cfg.FlipHorizontal,
            Animation = "idle",
        };
        AddChild(_sprite);

        Texture2D first = frames.GetFrameTexture("idle", 0);
        Vector2 size = first.GetSize();
        _baseCanvasH = size.Y;
        _baseCanvasW = size.X;
        _baseOffset = new Vector2(-size.X / 2f, -size.Y + _cfg.YOffset);

        float scale = TargetHeight > 0
            ? (TargetHeight * _cfg.SizeMultiplier) / (size.Y * 0.868f)
            : 1f;
        _baseScale = scale;
        _sprite.Scale = new Vector2(scale, scale);
        _sprite.Offset = _baseOffset;
        _sprite.Play("idle");
        Active = this;
        _homePos = Position;
        UpdateOffset();

        CombatManager.Instance.CombatEnded += OnCombatEnded;
        if (Entity != null) Entity.Died += OnDied;
        MainFile.Logger.Info($"[JinMod] 立绘就绪：{size.X}x{size.Y} 缩放 {scale:0.00}");
    }

    private void LoadOffsets()
    {
        const string path = FrameDir + "offsets.json";
        try
        {
            if (!ResourceLoader.Exists(path)) return;
            using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
            if (file == null) return;

            using var doc = JsonDocument.Parse(file.GetAsText());
            foreach (string key in new[] { "idle", "glove", "guard", "crouch", "hit" })
            {
                if (!doc.RootElement.TryGetProperty(key, out JsonElement arr)) continue;
                var list = new List<float>();
                foreach (JsonElement item in arr.EnumerateArray())
                {
                    list.Add((float)item.GetDouble());
                }
                _deltas[key] = list.ToArray();
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 读取偏移表失败：{e.Message}");
        }
    }

    /// <summary>
    /// 读取 anims.json 里每个动作自己的画布高度 / 竖直修正。
    ///
    /// 有些动作（如冻牙冰刃）的姿势更高，切帧时画布被加高了（1333x1088 / 1333x1184）。
    /// 如果不管，纹理会以左下角对齐到基准画布，导致整个人向下偏 320 / 416 像素。
    /// 这里把画布高度差补回去，让所有动作的「脚底」都落在同一条线上。
    /// </summary>
    private void LoadAnimMeta()
    {
        const string path = FrameDir + "anims.json";
        try
        {
            if (!ResourceLoader.Exists(path)) return;
            using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
            if (file == null) return;

            using var doc = JsonDocument.Parse(file.GetAsText());
            if (!doc.RootElement.TryGetProperty("anims", out JsonElement anims)) return;

            foreach (JsonProperty anim in anims.EnumerateObject())
            {
                JsonElement v = anim.Value;
                if (v.ValueKind != JsonValueKind.Object) continue;

                if (v.TryGetProperty("canvas", out JsonElement canvas)
                    && canvas.ValueKind == JsonValueKind.Array
                    && canvas.GetArrayLength() >= 2)
                {
                    _animCanvasW[anim.Name] = (float)canvas[0].GetDouble();
                    _animCanvasH[anim.Name] = (float)canvas[1].GetDouble();
                }

                if (v.TryGetProperty("y_offset", out JsonElement yo)
                    && yo.ValueKind == JsonValueKind.Number)
                {
                    _animYOffset[anim.Name] = (float)yo.GetDouble();
                }
            }

            MainFile.Logger.Info($"[JinMod] 动作画布信息：{_animCanvasH.Count} 条 canvas，{_animYOffset.Count} 条 y_offset");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 读取 anims.json 失败：{e.Message}");
        }
    }

    private SpriteFrames? BuildFrames()
    {
        var frames = new SpriteFrames();
        AddFrames(frames, "idle", FrameCount("idle"), _cfg.IdleFps, loop: true);

        foreach (string anim in OneShots)
        {
            float fps = anim switch
            {
                "glove" => _cfg.GloveFps,
                "hit" => _cfg.HitFps,
                "victory" => _cfg.VictoryFps,
                "overload" => _cfg.OverloadFps,
                "attack" => _cfg.AttackFps,
                "ice_fang_blade" => _cfg.IceFangBladeFps,
                "ice_fang_blade_od" => _cfg.IceFangBladeOdFps,
                "void_snowstorm" => _cfg.VoidSnowstormFps,
                "void_snowstorm_parry" => _cfg.VoidSnowstormParryFps,
                "void_snowstorm_dash" => _cfg.VoidSnowstormDashFps,
                "void_snowstorm_end" => _cfg.VoidSnowstormEndFps,
                "death" => _cfg.DeathFps,
                _ => _cfg.GuardFps,
            };
            AddFrames(frames, anim, FrameCount(anim), fps, loop: false);
        }

        if (!frames.HasAnimation("idle") || frames.GetFrameCount("idle") == 0) return null;

        // 打完一行日志，方便定位「某个动作没播出来」到底是没注册还是 0 帧
        try
        {
            MainFile.Logger.Info("[JinMod] 动作帧：" + string.Join(", ",
                frames.GetAnimationNames().Select(a => $"{a}={frames.GetFrameCount(a)}")));
        }
        catch
        {
        }

        return frames;
    }

    private static int FrameCount(string anim)
        => FrameCounts.TryGetValue(anim, out int n) ? n : FramesPerAnim;

    private static void AddFrames(SpriteFrames frames, string anim, int count, float fps, bool loop)
    {
        if (frames.HasAnimation(anim)) frames.RemoveAnimation(anim);
        frames.AddAnimation(anim);
        frames.SetAnimationSpeed(anim, fps);
        frames.SetAnimationLoop(anim, loop);

        for (int i = 0; i < count; i++)
        {
            string path = $"{FrameDir}{anim}_{i:00}.png";
            if (!ResourceLoader.Exists(path)) continue;
            Texture2D? tex = ResourceLoader.Load<Texture2D>(path);
            if (tex == null) continue;
            frames.AddFrame(anim, tex);
        }
    }

    public override void _Process(double delta)
    {
        if (_sprite == null || !IsInstanceValid(_sprite)) return;

        if (_dead)
        {
            try
            {
                SpriteFrames? frames = _sprite.SpriteFrames;
                if (frames != null && frames.HasAnimation("death"))
                {
                    if (_sprite.Animation != "death")
                    {
                        _sprite.Play("death");
                        _sprite.Frame = 0;
                    }
                    else if (!_sprite.IsPlaying())
                    {
                        _sprite.Frame = frames.GetFrameCount("death") - 1;
                        _sprite.Pause();
                    }
                }
                UpdateOffset();
            }
            catch
            {
            }
            return;
        }

        if (!_sprite.IsPlaying())
        {
            if (_holdOnFinish)
            {
                // 停在最后一帧，等演出继续（当身架势要停住等敌人出手），不要回待机
                UpdateOffset();
                return;
            }
            _sprite.Play("idle");
            Active = this;
            _idleTime = 0;
            _lastFrame = -1;
            UpdateOffset();
            return;
        }

        if (_sprite.Animation == "idle")
        {
            _idleTime += delta;
            if (_idleTime >= _cfg.GloveInterval && _sprite.SpriteFrames.HasAnimation("glove"))
            {
                _idleTime = 0;
                PlayOnce("glove");
            }
        }

        UpdateOffset();
    }

    public override void _ExitTree()
    {
        if (Active == this) Active = null;
        if (CombatManager.Instance != null) CombatManager.Instance.CombatEnded -= OnCombatEnded;
    }


    /// <summary>受击（由「受到攻击伤害」驱动）。</summary>
    private void OnDied(Creature creature)
    {
        // 死亡事件在游戏的死亡流程里触发，此时节点可能已销毁、也可能不在主线程。
        // 这里只置标记并延迟到主线程，绝不直接操作节点——
        // 一旦抛异常会打断游戏的死亡结算（表现为卡住、不结算）。
        _dead = true;
        try
        {
            Callable.From(TryStartDeath).CallDeferred();
        }
        catch
        {
        }
    }

    private void TryStartDeath()
    {
        try
        {
            if (!IsInstanceValid(this) || _sprite == null || !IsInstanceValid(_sprite)) return;
            SpriteFrames? frames = _sprite.SpriteFrames;
            if (frames == null || !frames.HasAnimation("death")) return;
            if (frames.GetFrameCount("death") == 0) return;

            _sprite.Play("death");
            _sprite.Frame = 0;
            _lastFrame = -1;
            UpdateOffset();
            MainFile.Logger.Info("[JinMod] 死亡动作播放");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 死亡动作播放失败（已忽略）：{e.Message}");
        }
    }

    public void PlayHit() => PlayOnce("hit", restart: true);

    /// <summary>防御成功（由「伤害被格挡吸收」驱动，随机站姿/蹲姿）。</summary>
    public void PlayGuard()
    {
        string pick = Guards[Random.Shared.Next(Guards.Length)];
        PlayOnce(pick, restart: true);
    }

    private void OnCombatEnded(object room)
    {
        // 战斗结束时播放胜利动作
        PlayVictory();
    }

    private double _lastAttackAt = -999;

    /// <summary>卡牌专属动作演到什么时候（秒）。这之前不播通用攻击动作，免得把专属动作顶掉。</summary>
    private double _cardAnimUntil;

    /// <summary>轻攻击动作（攻击牌造成伤害时触发，带 0.15s 防抖）。</summary>
    public void PlayAttack()
    {
        double now = Time.GetTicksMsec() / 1000.0;
        if (now < _cardAnimUntil) return;
        if (now - _lastAttackAt < 0.15) return;
        _lastAttackAt = now;
        PlayOnce("attack", restart: true);
    }

    /// <summary>
    /// 卡牌专属动作（冻牙冰刃）：打这张牌时播它自己的动作。
    /// overload = 这张牌触发了超载 → 换成超载版（普通版前 25 帧 + 超载专用 27 帧）。
    /// 演出期间通用攻击动作让位，播完自动回待机。
    /// </summary>
    public void PlayIceFangBlade(bool overload = false)
    {
        string anim = overload ? "ice_fang_blade_od" : "ice_fang_blade";
        double now = Time.GetTicksMsec() / 1000.0;
        int frames = FrameCount(anim);
        float fps = overload ? _cfg.IceFangBladeOdFps : _cfg.IceFangBladeFps;
        if (fps < 0.1f) fps = 20f;
        _cardAnimUntil = now + frames / fps;
        PlayOnce(anim, restart: true);
    }

    /// <summary>超载动作（打出超载绝刀时触发）。</summary>
    public void PlayOverload() => PlayOnce("overload", restart: true);

    // ---------------- 虚空刃雪风 ----------------

    /// <summary>没触发当身：整段 8 帧打完就回待机。</summary>
    public void PlayVoidSnowstorm()
    {
        double now = Time.GetTicksMsec() / 1000.0;
        float fps = _cfg.VoidSnowstormFps;
        if (fps < 0.1f) fps = 16f;
        _cardAnimUntil = now + FrameCount("void_snowstorm") / fps;
        MainFile.Logger.Info($"[JinMod] 播放虚空刃雪风（普通版）：{FrameCount("void_snowstorm")} 帧 @ {fps}fps");
        PlayOnce("void_snowstorm", restart: true);
    }

    /// <summary>触发当身：先摆架势，播完停住不动，等敌人出手。</summary>
    public void PlayVoidSnowstormParry()
    {
        float fps = _cfg.VoidSnowstormParryFps;
        if (fps < 0.1f) fps = 12f;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_snowstorm_parry") / fps;
        PlayHold("void_snowstorm_parry");
    }

    /// <summary>冲刺段（jn433 00~23，前 2 帧是原本的架势）：压低起跑 → 横向飞身斩。位移由 DashToAsync 负责。</summary>
    public void PlayVoidSnowstormDash()
    {
        float fps = _cfg.VoidSnowstormDashFps;
        if (fps < 0.1f) fps = 14f;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_snowstorm_dash") / fps;
        PlayOnce("void_snowstorm_dash", restart: true);
    }

    /// <summary>
    /// 接下来这段时间不播通用轻攻击（卡牌演出还没演完，别被伤害回调顶掉）。
    /// </summary>
    public void SuppressGenericAttack(float seconds)
    {
        if (seconds <= 0f) return;
        double now = Time.GetTicksMsec() / 1000.0;
        _cardAnimUntil = Math.Max(_cardAnimUntil, now + seconds);
    }

    /// <summary>收招段（jn433 24~36）：跑回原位后打完，回待机。</summary>
    public void PlayVoidSnowstormEnd()
    {
        float fps = _cfg.VoidSnowstormEndFps;
        if (fps < 0.1f) fps = 20f;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_snowstorm_end") / fps;
        PlayOnce("void_snowstorm_end", restart: true);
    }

    /// <summary>该动作按当前帧率播完需要多少秒。</summary>
    public float DurationOf(string anim)
    {
        float fps = anim switch
        {
            "void_snowstorm" => _cfg.VoidSnowstormFps,
            "void_snowstorm_parry" => _cfg.VoidSnowstormParryFps,
            "void_snowstorm_dash" => _cfg.VoidSnowstormDashFps,
            "void_snowstorm_end" => _cfg.VoidSnowstormEndFps,
            "ice_fang_blade" => _cfg.IceFangBladeFps,
            "ice_fang_blade_od" => _cfg.IceFangBladeOdFps,
            _ => 20f,
        };
        if (fps < 0.1f) fps = 20f;
        return FrameCount(anim) / fps;
    }

    /// <summary>冲刺终点默认落在敌人身后多少像素（本地单位）。</summary>
    public const float BehindOffsetPx = 210f;

    /// <summary>冲刺落点相对（最右侧）敌人中心的偏移（visuals.json 可调，缺省 210；负数 = 停在敌人正面一侧）。</summary>
    public float BehindOffset
        => Mathf.Abs(_cfg.VoidSnowstormBehindOffset) > 1f ? _cfg.VoidSnowstormBehindOffset : BehindOffsetPx;

    /// <summary>位移"瞬移"发生在冲刺动画的第几帧之后（0 基，13 = jn433_13 → jn433_14 之间）。</summary>
    public int JumpFrame
        => _cfg.VoidSnowstormJumpFrame >= 0f ? (int)_cfg.VoidSnowstormJumpFrame : 13;

    /// <summary>瞬移这一步吃掉整段位移的百分比。</summary>
    public float JumpShare
        => _cfg.VoidSnowstormJumpShare > 0.05f ? Mathf.Clamp(_cfg.VoidSnowstormJumpShare, 0.2f, 0.95f) : 0.83f;

    /// <summary>该动作第 frameIndex 帧播完的时刻（秒）。位移突变就卡在这个时间点。</summary>
    public float TimeOfFrameEnd(string anim, int frameIndex)
    {
        int n = FrameCount(anim);
        if (n <= 0) return 0f;
        int clamped = Math.Clamp(frameIndex + 1, 0, n);
        return DurationOf(anim) * clamped / n;
    }

    /// <summary>
    /// 单向冲刺到指定本地 X：冲到敌人身后停住，不换边、不翻面，跑完就停在目标点。
    ///
    /// 位移分三段，做出"闪过"的感觉：
    ///   ① 到 jumpAtSeconds 为止，只走 preShare（小幅前压蓄力）；
    ///   ② 那一刻瞬间再推进 jumpShare（jn433_13 → jn433_14 的大位移，主要距离都在这一步）；
    ///   ③ 剩下的一点距离滑停到敌人身后。
    ///
    /// onPass：在第 ② 步（穿过敌人）那一刻结算伤害，和瞬移同帧发生。
    /// </summary>
    public async Task DashToAsync(float targetLocalX, float seconds, Func<Task>? onPass = null,
        float jumpAtSeconds = -1f, float preShare = 0.12f, float jumpShare = 0.83f)
    {
        if (!IsInsideTree() || seconds <= 0.01f)
        {
            TeleportHome();
            return;
        }

        Vector2 home = _homePos;
        float travel = targetLocalX - home.X;
        if (Mathf.Abs(travel) < 1f)
        {
            TeleportHome();
            return;
        }

        // 没有指定瞬移时刻就当普通的一段缓出
        bool hasJump = jumpAtSeconds > 0.001f && jumpAtSeconds < seconds - 0.001f;
        float jumpAt = hasJump ? jumpAtSeconds : seconds;
        preShare = Mathf.Clamp(preShare, 0f, 0.4f);
        jumpShare = Mathf.Clamp(jumpShare, 0.2f, 1f - preShare);

        float preEnd = home.X + travel * preShare;
        float jumpEnd = home.X + travel * (preShare + jumpShare);

        Tween? tween = null;
        try
        {
            Position = home;
            tween = CreateTween();
            // ① 蓄力：慢一点压出去
            tween.TweenProperty(this, "position:x", hasJump ? preEnd : targetLocalX, jumpAt)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(hasJump ? Tween.EaseType.In : Tween.EaseType.Out);

            if (hasJump)
            {
                // ② 瞬移：直接把坐标推过去，中间不留过渡帧
                tween.TweenCallback(Callable.From(() =>
                {
                    if (IsInstanceValid(this)) Position = new Vector2(jumpEnd, Position.Y);
                }));
                // ③ 滑停到落点
                tween.TweenProperty(this, "position:x", targetLocalX, Mathf.Max(0.05f, seconds - jumpAt))
                    .SetTrans(Tween.TransitionType.Cubic)
                    .SetEase(Tween.EaseType.Out);
            }

            Task finished = AwaitSignal(tween, Tween.SignalName.Finished);
            // 定时器兜底：tween 被中途杀掉也不会把卡牌流程挂住（留出结算伤害的时间）
            Task timeout = AwaitSignal(GetTree().CreateTimer(seconds + 1.5f), SceneTreeTimer.SignalName.Timeout);

            if (onPass != null)
            {
                await WaitSeconds(jumpAt);
                try
                {
                    await onPass();
                }
                catch (Exception passError)
                {
                    // 伤害结算出错不能连累后面的收招
                    MainFile.Logger.Warn($"[JinMod] 冲刺途中结算伤害失败（已忽略）：{passError.Message}");
                }
            }

            await Task.WhenAny(finished, timeout);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 冲刺位移失败（已忽略）：{e.Message}");
        }
        finally
        {
            tween?.Kill();
            // 冲刺是单向的：跑完就停在敌人身后，收招结束后再瞬移回原位
            if (IsInstanceValid(this)) Position = new Vector2(targetLocalX, home.Y);
        }
    }

    /// <summary>演出收尾：直接瞬移回出牌前的位置（不播"跑回来"的动作）。</summary>
    public void TeleportHome()
    {
        if (!IsInstanceValid(this)) return;
        Position = _homePos;
    }

    /// <summary>
    /// 出牌瞬间记一次「原位」：之后冲刺 → 收招结束的瞬移都会回到这个点。
    /// 平时站位不变，记一次只是防止布局在上次记录之后变过。
    /// </summary>
    public void CaptureHome()
    {
        if (!IsInstanceValid(this)) return;
        _homePos = Position;
    }

    /// <summary>全局 X 换算成本节点父级里的本地 X。</summary>
    public float LocalXFor(float globalX)
    {
        try
        {
            if (GetParent() is Node2D parent)
            {
                return parent.ToLocal(new Vector2(globalX, GlobalPosition.Y)).X;
            }
        }
        catch
        {
            // 拿不到父节点时按"自身位移"换算
        }
        return Position.X + (globalX - GlobalPosition.X);
    }

    /// <summary>冲刺落点：敌人中心再往后 <see cref="BehindOffsetPx"/>，也就是敌人身后。</summary>
    public float TargetLocalXFor(float enemyGlobalX, float behindOffset = BehindOffsetPx)
        => LocalXFor(enemyGlobalX) + behindOffset;

    private Task WaitSeconds(float seconds)
        => AwaitSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    private async Task AwaitSignal(GodotObject source, StringName signal)
    {
        await ToSignal(source, signal);
    }

    /// <summary>胜利结算动作（战斗结束时触发）。</summary>
    public void PlayVictory() => PlayOnce("victory", restart: true);

    private void PlayOnce(string anim, bool restart = false, bool holdFinish = false)
    {
        try
        {
            if (_sprite == null || !IsInstanceValid(_sprite))
            {
                MainFile.Logger.Warn($"[JinMod] 播 {anim} 失败：立绘节点无效");
                return;
            }
            SpriteFrames? frames = _sprite.SpriteFrames;
            if (frames == null)
            {
                MainFile.Logger.Warn($"[JinMod] 播 {anim} 失败：没有 SpriteFrames");
                return;
            }
            if (!frames.HasAnimation(anim))
            {
                MainFile.Logger.Warn($"[JinMod] 播 {anim} 失败：动作未注册");
                return;
            }
            if (frames.GetFrameCount(anim) == 0)
            {
                MainFile.Logger.Warn($"[JinMod] 播 {anim} 失败：动作有 0 帧（图片没加载到）");
                return;
            }
            if (!restart && _sprite.Animation == anim) return;

            _holdOnFinish = holdFinish;
            _sprite.Play(anim);
            _sprite.Frame = 0;
            _lastFrame = -1;
            UpdateOffset();
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 播放动作 {anim} 失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>
    /// 播一段动作并停在最后一帧，等外部推进到下一段（当身架势用）。
    /// </summary>
    public void PlayHold(string anim) => PlayOnce(anim, restart: true, holdFinish: true);

    /// <summary>
    /// 统一计算并应用位置偏移：
    /// 基准 + 动作微调 + 逐帧微调 - 摆动补偿。
    /// </summary>
    private void UpdateOffset()
    {
        if (_sprite == null) return;

        string anim = _sprite.Animation;
        int frame = _sprite.Frame;

        AnimOffset extra = _cfg.OffsetFor(anim, frame);

        float sway = 0f;
        if (_cfg.SwayBlend > 0.0001f
            && _deltas.TryGetValue(anim, out float[]? table)
            && frame >= 0 && frame < table.Length)
        {
            sway = table[frame] * _cfg.SwayBlend;
        }

        // 动作缩放（默认 1.0，不影响现有动作）
        float animScale = _baseScale * _cfg.ScaleFor(anim);
        if (!Mathf.IsEqualApprox(_sprite.Scale.X, animScale))
        {
            _sprite.Scale = new Vector2(animScale, animScale);
        }

        float flip = _cfg.FlipHorizontal ? -1f : 1f;

        // 该动作自己的画布尺寸修正：把脚底和人物中心重新对齐到基准画布
        float canvasFixY = 0f;
        if (_animYOffset.TryGetValue(anim, out float yOffset))
        {
            canvasFixY = yOffset;
        }
        else if (_animCanvasH.TryGetValue(anim, out float h) && _baseCanvasH > 0f)
        {
            canvasFixY = -(h - _baseCanvasH);
        }

        float baseX = _baseOffset.X;
        if (_animCanvasW.TryGetValue(anim, out float w) && _baseCanvasW > 0f && w != _baseCanvasW)
        {
            // 画布宽度不同 → 按自己的宽度重新水平居中，避免横向跑偏
            baseX = -w / 2f;
        }

        _sprite.Offset = new Vector2(
            baseX + extra.X * flip - sway,
            _baseOffset.Y + canvasFixY + extra.Y);
    }

    /// <summary>调试：立即播放某个动作。</summary>
    public void PlayDebug(string anim) => PlayOnce(anim, restart: true);

    /// <summary>当前可用的动作名。</summary>
    public IEnumerable<string> AvailableAnimations
        => _sprite?.SpriteFrames?.GetAnimationNames() ?? Array.Empty<string>();

}