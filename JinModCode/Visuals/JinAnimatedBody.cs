using MegaCrit.Sts2.Core.Combat;
using System.Text.Json;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Rooms;
using JinMod.JinModCode.Mechanics;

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
        ["void_od_stance"] = 3,
        ["void_od_draw1"] = 14,
        ["void_od_flash"] = 4,
        ["void_od_draw2"] = 4,
        ["void_od_end"] = 15,
        ["ice_wing"] = 23,
        ["purgatory_night"] = 22,
        ["purgatory_night_end"] = 30,
        // BOSS 战开场
        ["intro_wait"] = 4,
        ["intro_draw1"] = 7,
        ["intro_draw2"] = 8,
        ["ice_sword_form"] = 5,
        ["ice_sword_break"] = 4,
    };

    private static readonly string[] OneShots =
    [
        "glove", "guard", "crouch", "hit", "victory", "overload", "attack", "death",
        "ice_fang_blade", "ice_fang_blade_od",
        "void_snowstorm", "void_snowstorm_parry", "void_snowstorm_dash", "void_snowstorm_end",
        "void_od_stance", "void_od_draw1", "void_od_flash", "void_od_draw2", "void_od_end",
        "ice_wing",
        "purgatory_night", "purgatory_night_end",
        "intro_draw1", "intro_draw2",
    ];

    /// <summary>冰剑（独立精灵）的两个动作。</summary>
    private static readonly string[] SwordAnims = ["ice_sword_form", "ice_sword_break"];
    private static readonly string[] Guards = ["guard", "crouch"];

    /// <summary>当前场景中的立绘实例（调试指令用）。</summary>
    public static JinAnimatedBody? Active { get; private set; }

    private AnimatedSprite2D _sprite = null!;
    /// <summary>冰剑（BOSS 战开场用），和主图共用同一套画布坐标与缩放。</summary>
    private AnimatedSprite2D? _swordSprite;
    private Vector2 _swordOffset;
    private JinVisualSettings _cfg = new();    private double _idleTime;    private Vector2 _baseOffset;
    private float _baseScale = 1f;
    private bool _dead;

    // ---------- 炼狱冰夜：定格随机抖动 ----------

    /// <summary>是不是正处在「定格随机换帧」状态。</summary>
    private bool _flickering;

    private float _flickerTimer;
    private float _flickerInterval = 0.15f;
    private int _flickerFrom;
    private int _flickerTo;

    /// <summary>抖动是在哪个动作上做的；中途动作被顶掉（受击等）就不要再改帧号了。</summary>
    private string _flickerAnim = "";

    // ---------- 超载残影 ----------

    /// <summary>残影对象池：循环复用，避免每次生成都 new 节点。</summary>
    private readonly List<Sprite2D> _ghosts = [];

    /// <summary>每个槽位最近一次被使用的序号（0 = 空槽），用来换算「第几帧」。</summary>
    private readonly List<int> _ghostGen = [];

    private int _ghostCursor;
    private int _trailGen;
    private double _lastGhostAt = -999;
    private bool _spawnLogged;
    private int _spawnCount;
    private CanvasItemMaterial? _additiveMat;

    /// <summary>上一帧的快照（纹理 + 当时的位移/缩放），生成残影时用它还原。</summary>
    private string _trailAnim = "";
    private int _trailFrame = -1;
    private Texture2D? _trailTex;
    private Vector2 _trailOffset;
    private Vector2 _trailScale = Vector2.One;
    private bool _trailFlip;

    // ---------- 须佐形态（白面残影） ----------

    /// <summary>叠在琴恩身上的白面精灵：独立的一整个 AnimatedSprite2D，不进残影池（所以不会留自己的上一帧）。</summary>
    private AnimatedSprite2D? _ghostSprite;

    private int _susanooFrames;
    private float _susanooCanvasW;
    private float _susanooCanvasH;
    private double _susanooEndAt = -1;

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

    /// <summary>每个动作内容相对画布中心的左右延伸（见 anims.json 的 bbox，画布像素）。</summary>
    private readonly Dictionary<string, Vector2> _animBBox = [];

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

        BuildSwordSprite();

        BuildGhostPool();
        InitTrailSnapshot();

        // 预加载白面残影（须佐形态）：否则第一次打出时那一帧要读 24 张贴图，会明显卡一下
        EnsureSusanoo();

        // 层级：纹章 → 冰剑 → 主图 → 超载残影 → 白面残影
        RestackChildren();

        CombatManager.Instance.CombatEnded += OnCombatEnded;
        CombatManager.Instance.CombatSetUp += OnCombatSetUp;
        if (Entity != null) Entity.Died += OnDied;
        MainFile.Logger.Info($"[JinMod] 立绘就绪：{size.X}x{size.Y} 缩放 {scale:0.00}");

        // 立绘可能是在战斗开始之后才建好的，这里补一次判断
        TryStartBossIntro(CombatManager.Instance.DebugOnlyGetState());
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

                if (v.TryGetProperty("bbox", out JsonElement bb)
                    && bb.ValueKind == JsonValueKind.Array
                    && bb.GetArrayLength() >= 2)
                {
                    _animBBox[anim.Name] = new Vector2((float)bb[0].GetDouble(), (float)bb[1].GetDouble());
                }

                // 须佐形态的白面残影：帧数 / 画布（有自己的一套图）
                if (anim.Name == "susanoo")
                {
                    if (v.TryGetProperty("frames", out JsonElement fr) && fr.ValueKind == JsonValueKind.Number)
                    {
                        _susanooFrames = fr.GetInt32();
                    }
                    _susanooCanvasW = _animCanvasW.TryGetValue("susanoo", out float sw) ? sw : 0f;
                    _susanooCanvasH = _animCanvasH.TryGetValue("susanoo", out float sh) ? sh : 0f;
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
        // BOSS 战开场的「等待」是循环的
        AddFrames(frames, "intro_wait", FrameCount("intro_wait"), _cfg.IntroFps, loop: true);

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
                "void_od_stance" => _cfg.VoidOdStanceFps,
                "void_od_draw1" => _cfg.VoidOdDraw1Fps,
                "void_od_flash" => _cfg.VoidOdFlashFps,
                "void_od_draw2" => _cfg.VoidOdDraw2Fps,
                "void_od_end" => _cfg.VoidOdEndFps,
                "ice_wing" => _cfg.IceWingFps,
                "purgatory_night" => _cfg.PurgatoryNightFps,
                "purgatory_night_end" => _cfg.PurgatoryNightEndFps,
                "intro_draw1" => _cfg.IntroFps,
                "intro_draw2" => _cfg.IntroFps,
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

    /// <summary>
    /// 冰剑精灵：和主图共用同一张画布尺寸与缩放，所以只要用同一套「底边对齐」摆上去，
    /// 两者的相对位置就是生成时定好的，不需要再算偏移。
    /// </summary>
    private void BuildSwordSprite()
    {
        try
        {
            var frames = new SpriteFrames();
            foreach (string anim in SwordAnims)
            {
                AddFrames(frames, anim, FrameCount(anim), _cfg.IntroFps, loop: false);
            }
            if (!frames.HasAnimation("ice_sword_form") || frames.GetFrameCount("ice_sword_form") == 0)
            {
                MainFile.Logger.Warn("[JinMod] 冰剑帧缺失，开场动作将只有人物");
                return;
            }

            _swordSprite = new AnimatedSprite2D
            {
                Name = "JinIceSword",
                SpriteFrames = frames,
                Centered = false,
                Visible = false,
                FlipH = _cfg.FlipHorizontal,
                Animation = "ice_sword_form",
            };

            Texture2D first = frames.GetFrameTexture("ice_sword_form", 0);
            Vector2 size = first.GetSize();
            // 移动独立精灵，不在 PNG 内平移，避免冰圈下沿被画布裁掉。
            _swordOffset = new Vector2(-size.X / 2f, -size.Y + _cfg.YOffset + _cfg.IntroIceOffsetY);
            _swordSprite.Offset = _swordOffset;
            _swordSprite.Scale = _sprite.Scale;
            AddChild(_swordSprite);
            // 和人物处于同一 Z 层，以子节点顺序让冰剑先画、琴恩后画。
            // 不能减小 ZIndex：它会同时落到场景背景后，被树根等背景物遮住。
            _swordSprite.ZIndex = _sprite.ZIndex;
            MoveChild(_swordSprite, _sprite.GetIndex());
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 建冰剑精灵失败：{e.Message}");
        }
    }

    /// <summary>显示冰剑并从第 0 帧开始播「生成」。</summary>
    public void ShowIceSwordForm()
    {
        if (_swordSprite == null || !IsInstanceValid(_swordSprite)) return;
        _swordSprite.Visible = true;
        _swordSprite.Scale = _sprite.Scale;
        _swordSprite.Offset = _swordOffset;
        _swordSprite.FlipH = _sprite.FlipH;
        _swordSprite.Play("ice_sword_form");
    }

    /// <summary>冰剑碎裂（播完由调用方隐藏）。</summary>
    public void PlayIceSwordBreak()
    {
        if (_swordSprite == null || !IsInstanceValid(_swordSprite)) return;
        _swordSprite.Visible = true;
        _swordSprite.FlipH = _sprite.FlipH;
        _swordSprite.Play("ice_sword_break");
    }

    public void HideIceSword()
    {
        if (_swordSprite == null || !IsInstanceValid(_swordSprite)) return;
        _swordSprite.Visible = false;
        _swordSprite.Stop();
    }

    /// <summary>冰剑生成 / 碎裂各自的时长（秒）。</summary>
    public float IceSwordDuration(string anim)
    {
        int n = FrameCount(anim);
        float fps = _cfg.IntroFps < 0.1f ? 20f : _cfg.IntroFps;
        return n / fps;
    }

    // ---------------- BOSS 战开场 ----------------


    /// <summary>开场「等待」：循环播放，直到进入拔剑。</summary>
    public void PlayIntroWait()
    {
        try
        {
            if (_sprite == null || !IsInstanceValid(_sprite)) return;
            if (!_sprite.SpriteFrames.HasAnimation("intro_wait")) return;
            _holdOnFinish = false;
            _flickering = false;
            _flickerAnim = "";
            _sprite.SpeedScale = 1f;
            _sprite.Play("intro_wait");
            _sprite.Frame = 0;
            UpdateOffset();
            PlayVoice("intro_wait");        // Boss 开场台词（配置里配了 0.5 秒延迟 + 两句连播）
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 开场等待播放失败：{e.Message}");
        }
    }

    public void PlayIntroDraw1() => PlayOnce("intro_draw1", restart: true);
    public void PlayIntroDraw2() => PlayOnce("intro_draw2", restart: true);

    private void OnCombatSetUp(CombatState state)
    {
        TryStartBossIntro(state);
    }

    /// <summary>BOSS 战开场：每层 BOSS 战只播一次。</summary>
    private void TryStartBossIntro(CombatState? state)
    {
        try
        {
            if (state?.RunState?.CurrentRoom is not CombatRoom room) return;
            if (room.RoomType != RoomType.Boss) return;
            MainFile.Logger.Info("[JinMod] BOSS 战开场：立绘已就绪，尝试开演");
            _ = JinCinematics.PlayBossIntroIfBossAsync();
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] BOSS 战开场触发失败：{e.Message}");
        }
    }

    /// <summary>开场：站定多久后冰剑开始生成（秒）。</summary>
    public float IntroIceDelay => _cfg.IntroIceDelay;

    /// <summary>开场：站定多久后开始拔剑1（秒）。</summary>
    public float IntroDrawDelay => _cfg.IntroDrawDelay;

    private static int FrameCount(string anim)
        => FrameCounts.TryGetValue(anim, out int n) ? n : FramesPerAnim;
    /// <summary>某个动作的帧数（外部算「第几帧结算」时用）。</summary>
    public static int FramesOf(string anim) => FrameCount(anim);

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

        UpdateCrest();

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

                        // 死亡动作不走 PlayOnce，这里单独触发一次死亡语音
                        PlayVoice("death");
                    }
                    else if (!_sprite.IsPlaying())
                    {
                        _sprite.Frame = frames.GetFrameCount("death") - 1;
                        _sprite.Pause();
                    }
                }
                UpdateOffset();
                UpdateTrailAlphas();
                HideSusanoo();
            }
            catch
            {
            }
            return;
        }

        if (!_sprite.IsPlaying())
        {
            if (_flickering)
            {
                // 抖动期间帧号由 TickFrameFlicker 控制，别回待机
                TickFrameFlicker((float)delta);
                return;
            }
            if (_holdOnFinish)
            {
                // 停在最后一帧，等演出继续（当身架势要停住等敌人出手，五闪是每段接下一段）
                UpdateOffset();
                UpdateTrailAlphas();
                return;
            }
            _sprite.Play("idle");
            Active = this;
            _idleTime = 0;
            _lastFrame = -1;
            UpdateOffset();
            UpdateTrailAlphas();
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
        ProcessTrail();
        UpdateTrailAlphas();
        UpdateSusanoo();
    }

    public override void _ExitTree()
    {
        if (Active == this) Active = null;
        if (CombatManager.Instance != null)
        {
            CombatManager.Instance.CombatEnded -= OnCombatEnded;
            CombatManager.Instance.CombatSetUp -= OnCombatSetUp;
        }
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

    /// <summary>
    /// 直接进入死亡状态并播死亡动作 + 死亡语音。
    /// 给「游戏结束画面的死亡立绘」这类没有 Died 事件可等的场合用。
    /// </summary>
    public void PlayDeath()
    {
        _dead = true;
        TryStartDeath();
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
            PlayVoice("death");
            MainFile.Logger.Info("[JinMod] 死亡动作播放");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 死亡动作播放失败（已忽略）：{e.Message}");
        }
    }

    public void PlayHit() => PlayOnce("hit", restart: true);

    /// <summary>当前是否朝左（演出/战斗里会被镜像）。</summary>
    public bool FacingLeft => _sprite != null && IsInstanceValid(_sprite) && _sprite.FlipH;

    /// <summary>身体中心的世界坐标（剑气起点用）。</summary>
    public Vector2 BodyCenterGlobal => GlobalPosition + new Vector2(0f, -TargetHeight * 0.5f);

    /// <summary>防御成功（由「伤害被格挡吸收」驱动，随机站姿/蹲姿）。</summary>
    public void PlayGuard()
    {
        string pick = Guards[Random.Shared.Next(Guards.Length)];
        PlayOnce(pick, restart: true);
    }

    /// <summary>战斗结束时要不要延后播胜利姿势（卡牌演出还没演完）。</summary>
    private bool _pendingVictory;

    private void OnCombatEnded(object room)
    {
        // 战斗结束（例如这张牌把全场怪物斩杀）时，如果卡牌动作还没演完，
        // 先记下来，等动作播完再切胜利姿势——否则胜利动作会把收尾直接顶掉。
        if (IsPerformingMove)
        {
            _pendingVictory = true;
            MainFile.Logger.Info("[JinMod] 战斗已结束，等卡牌动作演完再播胜利动作");
            return;
        }

        PlayVictory();
    }

    /// <summary>卡牌演出收尾时调用：如果这期间战斗已经结束，补播胜利动作。</summary>
    private void FlushPendingVictory()
    {
        if (!_pendingVictory) return;
        _pendingVictory = false;
        PlayVictory();
    }

    /// <summary>
    /// 卡牌专属演出结束时调用：结束「正在演动作」状态，
    /// 这期间战斗若已结束就补播胜利动作，否则回待机。
    /// </summary>
    public void EndPerformingMove(bool playIdle = true)
    {
        IsPerformingMove = false;
        try
        {
            if (_pendingVictory)
            {
                FlushPendingVictory();
                return;
            }
            if (playIdle) PlayIdle();
        }
        catch
        {
        }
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
    public void PlayOverload() => PlayOnce("overload", restart: true, speedScale: Mathf.Max(0.05f, _cfg.OverloadSpeed));

    /// <summary>
    /// 须佐形态的入场演出：琴恩本体播「超载」动作，同时在同一个位置叠一个白面残影。
    /// 残影播的是白面自己的一套帧（susanoo_XX.png），透明约 0.5、略大于琴恩、朝向跟着琴恩。
    /// </summary>
    public void PlaySusanooForm()
    {
        // 入场期间不用琴恩纹章，改放白面的
        _crestSuppressJin = true;

        PlayOverload();
        StartSusanoo();

        // 白面的「虚空阵梦幻」台词：和琴恩的超载语音同时叠一层
        PlayOverlayVoice("susanoo");
        PlayCrest(hakumen: true);

        _crestSuppressJin = false;
    }

    /// <summary>判断某个动作是否本来就该放白面纹章（目前没有单独配置，保留给以后扩展）。</summary>
    private static bool IsHakumenCrestAnim(string anim) => false;

    /// <summary>
    /// 建好白面残影的精灵与帧（隐藏状态）。在 _Ready 里就调用一次，
    /// 避免第一次打出须佐形态时才去读 24 张贴图，导致出牌那一帧卡顿。
    /// </summary>
    private void EnsureSusanoo()
    {
        if (_ghostSprite != null && IsInstanceValid(_ghostSprite)) return;

        SusanooGhostSettings cfg = _cfg.SusanooGhost;
        if (!cfg.Enabled || _susanooFrames <= 0 || _sprite == null) return;

        try
        {
            var frames = new SpriteFrames();
            AddFrames(frames, "susanoo", _susanooFrames, cfg.Fps, loop: false);
            if (!frames.HasAnimation("susanoo") || frames.GetFrameCount("susanoo") == 0)
            {
                MainFile.Logger.Warn("[JinMod] 白面残影没有帧（images/charui/anim/susanoo_XX.png 缺失？）");
                return;
            }

            _ghostSprite = new AnimatedSprite2D
            {
                Name = "SusanooGhost",
                SpriteFrames = frames,
                Centered = false,
                FlipH = _sprite.FlipH,
                Animation = "susanoo",
                Visible = false,
            };
            AddChild(_ghostSprite);

            // 层级：残影池节点都在下面，白面这层放最上面（除非配置要求画在主图下）
            if (cfg.DrawOnTop)
            {
                MoveChild(_ghostSprite, GetChildCount() - 1);
            }
            else if (GetChildCount() > 0)
            {
                MoveChild(_ghostSprite, 0);
            }

            UpdateSusanooTransform();
            MainFile.Logger.Info($"[JinMod] 白面残影已预加载：{frames.GetFrameCount("susanoo")} 帧 @{cfg.Fps}fps");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 白面残影预加载失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>启动白面残影（不动琴恩本体）。</summary>
    private void StartSusanoo()
    {
        SusanooGhostSettings cfg = _cfg.SusanooGhost;
        if (!cfg.Enabled || _susanooFrames <= 0 || _sprite == null) return;

        try
        {
            EnsureSusanoo();                                  // 正常情况 _Ready 已经建好，这里只是兜底
            if (_ghostSprite == null || !IsInstanceValid(_ghostSprite)) return;

            _ghostSprite.Visible = true;
            float alpha = Mathf.Clamp(cfg.Alpha, 0f, 1f);
            _ghostSprite.Modulate = new Color(1f, 1f, 1f, alpha);
            float speed = Mathf.Max(0.05f, cfg.Speed);
            _ghostSprite.SpeedScale = speed;
            _ghostSprite.Play("susanoo");
            _ghostSprite.Frame = 0;

            _susanooEndAt = NowSeconds() + _susanooFrames / Math.Max(1f, cfg.Fps) / speed;
            UpdateSusanooTransform();
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 白面残影启动失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>每帧维护白面残影：跟朝向、到时/换动作就收起。</summary>
    private void UpdateSusanoo()
    {
        if (_ghostSprite == null || !IsInstanceValid(_ghostSprite) || !_ghostSprite.Visible) return;

        try
        {
            // 琴恩本体离开「overload」或时间到了就收起来
            if (_sprite == null || !IsInstanceValid(_sprite) || _sprite.Animation != "overload" || NowSeconds() > _susanooEndAt)
            {
                _ghostSprite.Visible = false;
                return;
            }

            UpdateSusanooTransform();
        }
        catch
        {
        }
    }

    private void UpdateSusanooTransform()
    {
        if (_ghostSprite == null || !IsInstanceValid(_ghostSprite) || _sprite == null || !IsInstanceValid(_sprite))
        {
            return;
        }

        SusanooGhostSettings cfg = _cfg.SusanooGhost;

        // 缩放 = 基准 × 「overload 动作自己的缩放」× 残影倍率。
        // 生成帧时已经按 1.15 放大过一次，所以 Scale=1.0 时白面比琴恩大约大 15%；
        // 乘上 ScaleFor("overload") 是为了跟着 overload 动作的缩放走，不会被它反超。
        float scale = _baseScale * _cfg.ScaleFor("overload") * cfg.Scale;
        if (!Mathf.IsEqualApprox(_ghostSprite.Scale.X, scale))
        {
            _ghostSprite.Scale = new Vector2(scale, scale);
        }

        float w = _susanooCanvasW > 0 ? _susanooCanvasW : _baseCanvasW;
        float h = _susanooCanvasH > 0 ? _susanooCanvasH : _baseCanvasH;

        // 跟琴恩一起吃「overload 动作的整体位移」（visuals.json 的 AnimOffsets.overload）
        AnimOffset jinOff = _cfg.OffsetFor("overload", 0);
        float flip = _sprite.FlipH ? -1f : 1f;

        _ghostSprite.Offset = new Vector2(
            -w / 2f + cfg.OffsetX + jinOff.X * flip,
            -h + cfg.OffsetY + jinOff.Y);

        // 朝向永远跟琴恩一致
        _ghostSprite.FlipH = _sprite.FlipH;
    }

    private static double NowSeconds() => Time.GetTicksMsec() / 1000.0;

    private void HideSusanoo()
    {
        try
        {
            if (_ghostSprite != null && IsInstanceValid(_ghostSprite)) _ghostSprite.Visible = false;
        }
        catch
        {
        }
    }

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

    // ---------- 虚空刃雪风·超载（五闪） ----------

    /// <summary>超载版架势（jn432 00~02，3 帧）：播完停住，等敌人出手。</summary>
    public void PlayVoidOdStance()
    {
        float fps = _cfg.VoidOdStanceFps;
        if (fps < 0.1f) fps = 12f;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_od_stance") / fps;
        PlayHold("void_od_stance");
        // 架势这一段要求画面上只有当前这一帧：进来的瞬间把之前的残影清掉
        ClearTrail();
    }

    /// <summary>一闪拔刀（jn433 00~13，14 帧）。</summary>
    public void PlayVoidOdDraw1()
    {
        float fps = _cfg.VoidOdDraw1Fps;
        if (fps < 0.1f) fps = 20f;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_od_draw1") / fps;
        // 停住最后一帧，别回站姿：下一段紧接着播（五闪是一气呵成的）
        PlayHold("void_od_draw1");
    }

    /// <summary>二~五闪拔刀（jn433 02~05，4 帧）。speed = 播放倍速（1 = 原速）。</summary>
    public void PlayVoidOdDraw2(float speed = 1f)
    {
        float fps = _cfg.VoidOdDraw2Fps;
        if (fps < 0.1f) fps = 20f;
        speed = Mathf.Max(0.05f, speed);
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_od_draw2") / (fps * speed);
        PlayOnce("void_od_draw2", restart: true, holdFinish: true, speedScale: speed);
    }

    /// <summary>一闪 / 二~五闪的穿身动作（4 帧）。speed = 播放倍速（1 = 原速）。</summary>
    public void PlayVoidOdFlash(float speed = 1f)
    {
        float fps = _cfg.VoidOdFlashFps;
        if (fps < 0.1f) fps = 24f;
        speed = Mathf.Max(0.05f, speed);
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_od_flash") / (fps * speed);
        PlayOnce("void_od_flash", restart: true, holdFinish: true, speedScale: speed);
    }

    /// <summary>收刀（jn414 09~14，jn414_10 定格共 7 帧，合计 12 帧）。</summary>
    public void PlayVoidOdEnd()
    {
        float fps = _cfg.VoidOdEndFps;
        if (fps < 0.1f) fps = 14f;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + FrameCount("void_od_end") / fps;
        PlayOnce("void_od_end", restart: true);
    }

    // ---------- 冰翼月鸣 ----------

    /// <summary>
    /// 冰翼月鸣：jn431 00~22 整段 23 帧，从起手一直播到收刀，不重播。
    /// 卡面的多段伤害只是在这一条里按时间点结算，所以不会出现「一段伤害两套动作」。
    /// </summary>
    public void PlayIceWing()
    {
        float fps = _cfg.IceWingFps;
        if (fps < 0.1f) fps = 22f;
        float duration = FrameCount("ice_wing") / fps;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + duration;
        PlayOnce("ice_wing", restart: true);
    }

    // ---------- 炼狱冰夜 ----------

    /// <summary>炼狱冰夜：jn450 00~21，起手 → 把剑插进地里 → 吊在剑上。</summary>
    public void PlayPurgatoryNight()
    {
        float fps = _cfg.PurgatoryNightFps;
        if (fps < 0.1f) fps = 20f;
        float duration = FrameCount("purgatory_night") / fps;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + duration;
        // 诊断：运行时的镜像状态决定「画面左边」到底对应文件哪一边
        try
        {
            MainFile.Logger.Info($"[JinMod] 炼狱冰夜起手：FlipH={_sprite.FlipH} " +
                                 $"节点缩放X={GlobalScale.X:0.###} 位置={Position} 全局X={GlobalPosition.X:0}");
        }
        catch
        {
        }
        PlayOnce("purgatory_night", restart: true);
    }

    /// <summary>炼狱冰夜：jn450 21~37，从吊在剑上一直演到落地收刀。</summary>
    public void PlayPurgatoryNightEnd()
    {
        float fps = _cfg.PurgatoryNightEndFps;
        if (fps < 0.1f) fps = 20f;
        float duration = FrameCount("purgatory_night_end") / fps;
        _cardAnimUntil = Time.GetTicksMsec() / 1000.0 + duration;
        PlayOnce("purgatory_night_end", restart: true);
    }

    /// <summary>炼狱冰夜：定格随机抖动持续多少秒（visuals.json 的 PurgatoryNightHoldSeconds）。</summary>
    public float PurgatoryHoldSeconds => Mathf.Max(0.5f, _cfg.PurgatoryNightHoldSeconds);

    /// <summary>炼狱冰夜：抖动每隔多久换一帧（秒）。</summary>
    public float FlickerInterval
        => _cfg.PurgatoryNightFlickerInterval > 0.03f ? _cfg.PurgatoryNightFlickerInterval : 0.15f;

    /// <summary>
    /// 在指定动作的 [from, to] 帧里随机抖动：切到该动作（如果已经退回待机了就切回来）、
    /// 停掉自动播放，改成定时随机换一帧。同一时刻只有一个帧被显示。
    ///
    /// 一定要带上 anim：靠「当前正在播的那个动作」是不行的——起手段播完后精灵可能已经
    /// 退回待机了，那时候再定格就会定在待机的帧上（表现就是「恢复成初始动作」）。
    /// </summary>
    public void BeginFrameFlicker(string anim, int from, int to, float interval)
    {
        if (_sprite == null || !IsInstanceValid(_sprite) || _sprite.SpriteFrames == null) return;

        SpriteFrames frames = _sprite.SpriteFrames;
        if (!frames.HasAnimation(anim)) return;

        int count = frames.GetFrameCount(anim);
        if (count <= 0) return;

        _flickerAnim = anim;
        _flickerFrom = Math.Clamp(from, 0, count - 1);
        _flickerTo = Math.Clamp(to, _flickerFrom, count - 1);
        _flickerInterval = Mathf.Max(0.03f, interval);
        _flickerTimer = 0f;
        _flickering = true;
        _holdOnFinish = true;          // 抖动期间不许回待机

        // 已经退回待机（或播到别的动作上）就切回这段动作再定格
        if (_sprite.Animation != anim)
        {
            _sprite.Play(anim);
        }
        _sprite.Pause();
        _sprite.Frame = _flickerTo;    // 停在抖动区间的最后一帧，接着从这里抖
        UpdateOffset();
    }

    /// <summary>结束抖动，交还控制权。</summary>
    public void EndFrameFlicker()
    {
        _flickering = false;
        _holdOnFinish = false;
        _flickerAnim = "";
    }

    private void TickFrameFlicker(float delta)
    {
        try
        {
            // 抖动期间动作被顶掉（受击 / 死亡之类）→ 直接收手，别把帧号设到越界
            if (_sprite.Animation != _flickerAnim)
            {
                EndFrameFlicker();
                return;
            }

            _flickerTimer += delta;
            if (_flickerTimer < _flickerInterval) return;
            _flickerTimer = 0f;
            if (_sprite.SpriteFrames == null) return;

            int span = _flickerTo - _flickerFrom + 1;
            if (span <= 1) return;

            int next = _flickerFrom + Random.Shared.Next(span);
            // 连续两帧同一个就看不出在抖，换到下一帧；始终只有一个帧号
            if (next == _sprite.Frame) next = _flickerFrom + (next - _flickerFrom + 1) % span;

            _sprite.Frame = next;
            UpdateOffset();
            UpdateTrailAlphas();
        }
        catch
        {
        }
    }

    /// <summary>
    /// 运行时微调某动作某帧的横向偏移（画布像素），立即生效。
    /// 素材的裁切框把帧间相对位置丢掉了，自动对齐只能到「大致对」，剩下的靠这个掰。
    /// </summary>
    public bool NudgeFrameX(string anim, int frame, float dx)
    {
        if (!_cfg.FrameOffsets.TryGetValue(anim, out List<AnimOffset>? list) || list == null) return false;
        if (frame < 0 || frame >= list.Count) return false;
        list[frame].X += dx;
        UpdateOffset();
        return true;
    }

    /// <summary>打印某动作当前的逐帧偏移（只列非 0 的）。</summary>
    public string DescribeFrameOffsets(string anim)
    {
        if (!_cfg.FrameOffsets.TryGetValue(anim, out List<AnimOffset>? list) || list == null) return "(没有这个动作)";
        var parts = new List<string>();
        for (int i = 0; i < list.Count; i++)
        {
            if (Mathf.Abs(list[i].X) > 0.01f || Mathf.Abs(list[i].Y) > 0.01f)
            {
                parts.Add($"{i}:{list[i].X:0.#}");
            }
        }
        return parts.Count == 0 ? "(全部为 0)" : string.Join("  ", parts);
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
            "void_od_stance" => _cfg.VoidOdStanceFps,
            "void_od_draw1" => _cfg.VoidOdDraw1Fps,
            "void_od_flash" => _cfg.VoidOdFlashFps,
            "void_od_draw2" => _cfg.VoidOdDraw2Fps,
            "void_od_end" => _cfg.VoidOdEndFps,
            "ice_wing" => _cfg.IceWingFps,
            "purgatory_night" => _cfg.PurgatoryNightFps,
            "purgatory_night_end" => _cfg.PurgatoryNightEndFps,
            "intro_wait" or "intro_draw1" or "intro_draw2" => _cfg.IntroFps,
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

    /// <summary>超载五闪：每次穿身后落点距敌人中心的距离（visuals.json 可调，缺省 210）。</summary>
    public float OdPassOffset
        => Mathf.Abs(_cfg.VoidOdPassOffset) > 1f ? _cfg.VoidOdPassOffset : BehindOffsetPx;

    /// <summary>超载五闪：收刀定格里那一记 15 点伤害落在第几帧（0 基）。</summary>
    public int OdBigHitFrame
        => _cfg.VoidOdBigHitFrame >= 0f ? (int)_cfg.VoidOdBigHitFrame : 4;

    /// <summary>超载五闪：二~五闪（拔刀 + 穿身）的播放倍速，1 = 原速。一闪和收刀不受影响。</summary>
    public float OdFastScale
        => _cfg.VoidOdFastScale > 0.1f ? _cfg.VoidOdFastScale : 1.6f;

    /// <summary>当前是不是朝右（素材原始朝右，FlipH = true 就是朝左）。</summary>
    public bool IsFacingRight
    {
        get
        {
            try
            {
                if (_sprite == null || !IsInstanceValid(_sprite)) return true;
                return !_sprite.FlipH;
            }
            catch { return true; }
        }
    }

    /// <summary>正在演卡牌动作（当身 / 五闪）。期间不许被「攻击转向」之类的逻辑打断。</summary>
    public bool IsPerformingMove { get; set; }

    /// <summary>超载五闪：落地后是否反向（左右两侧用同一个开关，保证两边完全镜像）。</summary>
    public bool OdEndFlip => _cfg.VoidOdEndFlip;

    /// <summary>当前视口宽度（屏幕像素）。</summary>
    public float ViewportWidth
    {
        get
        {
            try { return GetViewport()?.GetVisibleRect().Size.X ?? 0f; }
            catch { return 0f; }
        }
    }

    /// <summary>画布单位 → 屏幕像素的缩放（一般就是 1）。</summary>
    public float CanvasScaleX
    {
        get
        {
            try
            {
                float sx = GetCanvasTransform().Scale.X;
                return Mathf.Abs(sx) > 0.0001f ? sx : 1f;
            }
            catch { return 1f; }
        }
    }

    /// <summary>
    /// 超载五闪里「最靠右的那一帧」比原点多伸出多少（本地单位）。
    /// 用 anims.json 里离线量好的 bbox 换算，贴右边框时保证人物不被切。
    /// </summary>
    public float OdRightExtentLocal
    {
        get
        {
            float best = 0f;
            foreach (string anim in new[]
                     { "void_od_stance", "void_od_draw1", "void_od_flash", "void_od_draw2", "void_od_end" })
            {
                if (!_animBBox.TryGetValue(anim, out Vector2 box)) continue;
                best = Mathf.Max(best, box.Y * _baseScale * _cfg.ScaleFor(anim));
            }
            return best > 1f ? best : 250f;
        }
    }

    /// <summary>贴右边框时的落点（屏幕 X）：模型右边缘刚好贴在边框内。拿不到视口时返回 NaN。</summary>
    public float RightBorderViewportX
    {
        get
        {
            float w = ViewportWidth;
            if (w <= 1f) return float.NaN;
            return Mathf.Max(0f, w - 4f - OdRightExtentLocal * CanvasScaleX);
        }
    }

    /// <summary>超载五闪里「最靠左的那一帧」比原点多伸出多少（本地单位，正数）。</summary>
    public float OdLeftExtentLocal
    {
        get
        {
            float best = 0f;
            foreach (string anim in new[]
                     { "void_od_stance", "void_od_draw1", "void_od_flash", "void_od_draw2", "void_od_end" })
            {
                if (!_animBBox.TryGetValue(anim, out Vector2 box)) continue;
                best = Mathf.Max(best, -box.X * _baseScale * _cfg.ScaleFor(anim));
            }
            return best > 1f ? best : 250f;
        }
    }

    /// <summary>贴左边框时的落点（屏幕 X）：模型左边缘刚好贴在边框内。拿不到视口时返回 NaN。</summary>
    public float LeftBorderViewportX
    {
        get
        {
            float w = ViewportWidth;
            if (w <= 1f) return float.NaN;
            return Mathf.Min(w, 4f + OdLeftExtentLocal * CanvasScaleX);
        }
    }

    /// <summary>屏幕 X 换算成父节点本地 X（和 Position 同一坐标系）。</summary>
    public float LocalXForViewportX(float viewportX)
    {
        try
        {
            Transform2D canvas = GetCanvasTransform();
            Vector2 currentViewport = canvas * GlobalPosition;
            Vector2 want = new Vector2(viewportX, currentViewport.Y);
            Vector2 global = canvas.AffineInverse() * want;
            if (GetParent() is Node2D parent) return parent.ToLocal(global).X;
            return Position.X + (global.X - GlobalPosition.X);
        }
        catch
        {
            return Position.X;
        }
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

    /// <summary>让立绘朝向某个全局 X（敌人）。素材原始朝右，敌人在左边就镜像。</summary>
    public void SetFacingTowards(float globalX)
    {
        try
        {
            if (_sprite == null || !IsInstanceValid(_sprite)) return;
            _sprite.FlipH = globalX < GlobalPosition.X;
        }
        catch
        {
        }
    }

    /// <summary>直接指定朝右 / 朝左。</summary>
    public void SetFacingRight(bool faceRight)
    {
        try
        {
            if (_sprite == null || !IsInstanceValid(_sprite)) return;
            _sprite.FlipH = !faceRight;
        }
        catch
        {
        }
    }

    /// <summary>
    /// 翻转朝向（朝右 ↔ 朝左）。
    /// 五闪用它做「每次拔刀第一帧转身」：只翻转、不重新算方位，
    /// 这样连续五次也不会因为坐标比较出错而漂掉。
    /// </summary>
    public void FlipFacing()
    {
        try
        {
            if (_sprite == null || !IsInstanceValid(_sprite)) return;
            _sprite.FlipH = !_sprite.FlipH;
        }
        catch
        {
        }
    }

    /// <summary>
    /// 背对某个全局 X（闪到敌人身后时用）。
    /// 不依赖当前朝向，直接按「敌人在我左边 → 朝右」算，避免连续翻转时状态漂移。
    /// </summary>
    public void SetFacingAwayFrom(float globalX)
    {
        try
        {
            if (_sprite == null || !IsInstanceValid(_sprite)) return;
            // 敌人比我靠左 → 朝右（FlipH = false）；敌人靠右 → 朝左（FlipH = true）
            _sprite.FlipH = globalX > GlobalPosition.X;
        }
        catch
        {
        }
    }

    /// <summary>
    /// 穿身：前 crossAt 秒留在原地（放闪的动作），到点把坐标瞬间推到另一边，
    /// 同一瞬间结算这一段伤害（onCross），再等剩下的时间。
    /// </summary>
    public async Task CrossToAsync(float targetLocalX, float seconds, float crossAt,
        Func<Task>? onCross = null)
    {
        if (!IsInsideTree()) return;

        seconds = Mathf.Max(0.02f, seconds);
        float at = Mathf.Clamp(crossAt, 0.01f, seconds);

        await WaitSeconds(at);
        if (!IsInstanceValid(this)) return;

        Position = new Vector2(targetLocalX, Position.Y);

        if (onCross != null)
        {
            try
            {
                await onCross();
            }
            catch (Exception e)
            {
                MainFile.Logger.Warn($"[JinMod] 穿身伤害结算失败（已忽略）：{e.Message}");
            }
        }

        float rest = seconds - at;
        if (rest > 0.001f) await WaitSeconds(rest);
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

    /// <summary>语音播放器（懒建，挂在立绘节点下）。</summary>
    private AudioStreamPlayer? _voicePlayer;

    /// <summary>当前动作要顺序播放的语音队列（第一条在播时，其余在这里排队）。</summary>
    private readonly Queue<string> _voiceQueue = new();
    private float _voiceGap;

    /// <summary>当前语音对应的动作名（查 CutShortAt 用）。</summary>
    private string? _voiceAnim;

    /// <summary>「轮流播」用的游标：动作名 → 下一条该播第几条。</summary>
    private readonly Dictionary<string, int> _voiceCycleIndex = new();

    /// <summary>语音会话编号：每次新动作触发 +1，用来作废掉旧的「打断定时器」。</summary>
    private int _voiceToken;

    /// <summary>
    /// 按动作名播语音。配置里同一个动作可以配多条，**按顺序播**：
    /// 第一条播完（Finished）自动接第二条。
    /// 新动作触发会清空队列并从头播，避免上一段的语音串到下一段动作。
    /// </summary>
    /// <summary>
    /// 演出中途手动触发某条语音（按 Voice.Lines 的键名查）。
    /// 例：炼狱冰夜在「斩杀触发的那一帧」播第二段台词。
    /// </summary>
    public void PlayVoiceKey(string key) => PlayVoice(key);

    private void PlayVoice(string anim)
    {
        try
        {
            VoiceSettings cfg = _cfg.Voice;
            if (!cfg.Enabled) return;
            if (cfg.Lines == null) return;

            // 超载状态下优先查 `<动作名>@od` 这个键，没有就退回动作名本身
            string? key = anim;
            if (Entity != null && OverloadMechanics.IsOverloaded(Entity))
            {
                if (cfg.Lines.ContainsKey(anim + "@od")) key = anim + "@od";
            }

            if (!cfg.Lines.TryGetValue(key, out string[]? paths) || paths == null || paths.Length == 0) return;

            _voiceQueue.Clear();

            if (cfg.CycleOneOf != null && cfg.CycleOneOf.Contains(anim))
            {
                // 轮流播：第 1 次第 1 条、第 2 次第 2 条…计数每场战斗从 0 开始
                List<string> cyclePool = paths.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
                if (cyclePool.Count == 0) return;

                int index = _voiceCycleIndex.TryGetValue(anim, out int n) ? n : 0;
                _voiceQueue.Enqueue(cyclePool[index % cyclePool.Count]);
                _voiceCycleIndex[anim] = (index + 1) % cyclePool.Count;
            }
            else if (cfg.RandomOneOf != null && cfg.RandomOneOf.Contains(anim))
            {
                // 随机播其中一条：从候选里挑一条，不连播
                List<string> pool = paths.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
                if (pool.Count == 0) return;

                int pick = (int)GD.RandRange(0, pool.Count - 1);
                _voiceQueue.Enqueue(pool[pick]);
            }
            else
            {
                foreach (string p in paths)
                {
                    if (!string.IsNullOrWhiteSpace(p)) _voiceQueue.Enqueue(p);
                }
            }

            if (_voiceQueue.Count == 0) return;

            if (_voicePlayer == null || !IsInstanceValid(_voicePlayer))
            {
                _voicePlayer = new AudioStreamPlayer { Name = "JinVoicePlayer" };
                _voicePlayer.Finished += OnVoiceFinished;
                AddChild(_voicePlayer);
            }

            _voiceAnim = anim;
            _voiceToken++;

            // 句间间隔（上一句播完后等多久再播下一句）
            _voiceGap = 0f;
            if (cfg.GapBetweenLines != null) cfg.GapBetweenLines.TryGetValue(anim, out _voiceGap);

            _voicePlayer.Stop();
            _voicePlayer.VolumeDb = Mathf.LinearToDb(Mathf.Clamp(cfg.Volume, 0.001f, 1f));

            // 延迟起播（例：Boss 开场先站 0.5 秒再开口）
            float startDelay = 0f;
            if (cfg.StartDelay != null) cfg.StartDelay.TryGetValue(anim, out startDelay);
            if (startDelay > 0.02f && GetTree() != null)
            {
                int token = _voiceToken;
                SceneTreeTimer delayTimer = GetTree().CreateTimer(startDelay);
                delayTimer.Timeout += () =>
                {
                    if (token != _voiceToken) return;
                    PlayNextVoice(token);
                };
                return;
            }

            PlayNextVoice(_voiceToken);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 播放语音失败（已忽略）：{e.Message}");
        }
    }

    private void OnVoiceFinished()
    {
        if (_voiceQueue.Count == 0)
        {
            PlayNextVoice(_voiceToken);
            return;
        }

        // 句子之间留间隔
        if (_voiceGap > 0.02f && GetTree() != null)
        {
            int token = _voiceToken;
            SceneTreeTimer gapTimer = GetTree().CreateTimer(_voiceGap);
            gapTimer.Timeout += () =>
            {
                if (token != _voiceToken) return;
                PlayNextVoice(token);
            };
            return;
        }

        PlayNextVoice(_voiceToken);
    }

    /// <summary>播队列里的下一条；队列空了就停。</summary>
    private void PlayNextVoice(int token)
    {
        if (token != _voiceToken) return;                       // 这一轮语音已被新动作作废
        if (_voicePlayer == null || !IsInstanceValid(_voicePlayer)) return;

        while (_voiceQueue.Count > 0)
        {
            string path = _voiceQueue.Dequeue();
            AudioStreamWav? stream = JinVoice.Load(path);
            if (stream == null) continue;                       // 坏了就跳过，别卡住后面的

            _voicePlayer.Stream = stream;
            _voicePlayer.Play();

            // 后面还有语音、且这个动作配了「提前打断比例」→ 到点切下一句
            if (_voiceQueue.Count > 0 && GetCutShortAt(_voiceAnim) is float ratio && ratio > 0.05f && ratio < 0.99f)
            {
                double length = stream.GetLength();
                if (length > 0.05)
                {
                    ScheduleVoiceCut(token, length * ratio);
                }
            }

            return;
        }

        _voicePlayer.Stop();
    }

    private float GetCutShortAt(string? anim)
    {
        if (anim == null) return 0f;

        Dictionary<string, float>? table = _cfg.Voice.CutShortAt;
        return table != null && table.TryGetValue(anim, out float ratio) ? ratio : 0f;
    }

    /// <summary>到点打断当前语音并接下一句（token 变化则作废）。</summary>
    private void ScheduleVoiceCut(int token, double seconds)
    {
        SceneTree? tree = GetTree();
        if (tree == null) return;

        SceneTreeTimer timer = tree.CreateTimer(seconds);
        timer.Timeout += () =>
        {
            if (token != _voiceToken) return;
            if (_voicePlayer == null || !IsInstanceValid(_voicePlayer)) return;

            _voicePlayer.Stop();
            PlayNextVoice(token);
        };
    }

    /// <summary>叠加语音的播放器（与主语音互不打断）。</summary>
    private AudioStreamPlayer? _overlayPlayer;

    private readonly Queue<string> _overlayQueue = new();
    private float _overlayCutRatio;
    private int _overlayToken;

    /// <summary>
    /// 播「叠加语音」：从配置里随机选一组候选，在**独立播放器**上按顺序播，
    /// 不影响主语音（两路同时出声）。
    /// </summary>
    private void PlayOverlayVoice(string key)
    {
        try
        {
            VoiceSettings cfg = _cfg.Voice;
            if (!cfg.Enabled) return;
            if (cfg.Overlay == null || !cfg.Overlay.TryGetValue(key, out List<VoiceGroup>? groups)) return;
            if (groups == null || groups.Count == 0) return;

            VoiceGroup group = groups[(int)GD.RandRange(0, groups.Count - 1)];
            if (group?.Paths == null || group.Paths.Length == 0) return;

            _overlayQueue.Clear();
            foreach (string p in group.Paths)
            {
                if (!string.IsNullOrWhiteSpace(p)) _overlayQueue.Enqueue(p);
            }

            if (_overlayQueue.Count == 0) return;

            _overlayCutRatio = group.CutShortAt;

            if (_overlayPlayer == null || !IsInstanceValid(_overlayPlayer))
            {
                _overlayPlayer = new AudioStreamPlayer { Name = "JinOverlayVoicePlayer" };
                _overlayPlayer.Finished += OnOverlayFinished;
                AddChild(_overlayPlayer);
            }

            _overlayToken++;
            _overlayPlayer.Stop();
            _overlayPlayer.VolumeDb = Mathf.LinearToDb(Mathf.Clamp(cfg.Volume, 0.001f, 1f));
            PlayNextOverlay(_overlayToken);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 播放叠加语音失败（已忽略）：{e.Message}");
        }
    }

    private void OnOverlayFinished() => PlayNextOverlay(_overlayToken);

    private void PlayNextOverlay(int token)
    {
        if (token != _overlayToken) return;
        if (_overlayPlayer == null || !IsInstanceValid(_overlayPlayer)) return;

        while (_overlayQueue.Count > 0)
        {
            string path = _overlayQueue.Dequeue();
            AudioStreamWav? stream = JinVoice.Load(path);
            if (stream == null) continue;

            _overlayPlayer.Stream = stream;
            _overlayPlayer.Play();

            if (_overlayQueue.Count > 0 && _overlayCutRatio > 0.05f && _overlayCutRatio < 0.99f)
            {
                double length = stream.GetLength();
                if (length > 0.05) ScheduleOverlayCut(token, length * _overlayCutRatio);
            }

            return;
        }

        _overlayPlayer.Stop();
    }

    private void ScheduleOverlayCut(int token, double seconds)
    {
        SceneTree? tree = GetTree();
        if (tree == null) return;

        SceneTreeTimer timer = tree.CreateTimer(seconds);
        timer.Timeout += () =>
        {
            if (token != _overlayToken) return;
            if (_overlayPlayer == null || !IsInstanceValid(_overlayPlayer)) return;

            _overlayPlayer.Stop();
            PlayNextOverlay(token);
        };
    }

    /// <summary>纹章精灵（懒建，放在最底层）。</summary>
    private Sprite2D? _crestSprite;

    private double _crestStartAt = -1;
    private bool _crestFlipAtLaunch;
    private bool _crestIsHakumen;
    private bool _crestSuppressJin;

    /// <summary>
    /// 热重载 visuals.json：重新读文件并应用到当前立绘。
    /// 会重建残影池、重算位置；已经生成的动作帧（贴图/帧数）不会重读，改动作速度之类下次播就生效。
    /// </summary>
    public void ReloadSettings()
    {
        try
        {
            _cfg = JinVisualSettings.Load();

            ClearGhostPool();
            BuildGhostPool();
            InitTrailSnapshot();
            RestackChildren();

            UpdateOffset();
            UpdateSusanooTransform();

            MainFile.Logger.Info("[JinMod] visuals.json 已热重载");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 热重载失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>清掉已有的残影池节点（热重载 / 重新建池前调用）。</summary>
    private void ClearGhostPool()
    {
        foreach (Node child in GetChildren())
        {
            if (child is Sprite2D sprite && sprite.Name.ToString().StartsWith("JinGhost", StringComparison.Ordinal))
            {
                RemoveChild(child);
                child.QueueFree();
            }
        }

        // 列表也要清空，否则重建后 _ghosts 里会残留已释放的节点
        _ghosts.Clear();
        _ghostGen.Clear();
    }

    /// <summary>
    /// 统一排层级（从下到上）：
    /// 纹章 → 主图 → 超载残影 → 白面残影。
    /// DrawOnTop=false 的残影放到主图下面；须佐残影同理。
    /// 重建残影池之后必须调一次，否则新加的残影会跑到白面残影上面。
    /// </summary>
    private void RestackChildren()
    {
        try
        {
            bool trailOnTop = !_cfg.OverloadTrail.Enabled || _cfg.OverloadTrail.DrawOnTop;
            bool susanooOnTop = _cfg.SusanooGhost.DrawOnTop;

            var order = new List<Node>();

            if (_crestSprite != null && IsInstanceValid(_crestSprite)) order.Add(_crestSprite);

            if (!trailOnTop)
            {
                foreach (Sprite2D g in _ghosts)
                {
                    if (IsInstanceValid(g)) order.Add(g);
                }
            }

            // 只调整角色内部的先后顺序，不把冰剑降到背景所在的 Z 层。
            if (_swordSprite != null && IsInstanceValid(_swordSprite)) order.Add(_swordSprite);
            if (_sprite != null && IsInstanceValid(_sprite)) order.Add(_sprite);

            if (trailOnTop)
            {
                foreach (Sprite2D g in _ghosts)
                {
                    if (IsInstanceValid(g)) order.Add(g);
                }
            }

            if (_ghostSprite != null && IsInstanceValid(_ghostSprite))
            {
                if (susanooOnTop) order.Add(_ghostSprite);
                else order.Insert(order.Count > 1 ? 1 : 0, _ghostSprite);
            }

            int index = 0;
            foreach (Node node in order)
            {
                if (node.GetParent() == this) MoveChild(node, index++);
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 排层级失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>显示纹章特效。hakumen = true 用白面纹章。</summary>
    private void PlayCrest(bool hakumen)
    {
        try
        {
            CrestSettings cfg = _cfg.Crest;
            if (!cfg.Enabled) return;

            Texture2D? tex = ResourceLoader.Load<Texture2D>(hakumen ? cfg.HakumenImage : cfg.JinImage);
            if (tex == null)
            {
                MainFile.Logger.Warn($"[JinMod] 纹章图片加载失败：{(hakumen ? cfg.HakumenImage : cfg.JinImage)}");
                return;
            }

            if (_crestSprite == null || !IsInstanceValid(_crestSprite))
            {
                _crestSprite = new Sprite2D
                {
                    Name = "JinCrest",
                    Centered = true,
                };
                AddChild(_crestSprite);
                MoveChild(_crestSprite, 0);          // 最底层：背景之上、所有残影之下
            }

            _crestSprite.Texture = tex;
            _crestIsHakumen = hakumen;
            _crestFlipAtLaunch = _sprite != null && IsInstanceValid(_sprite) && _sprite.FlipH;
            // 诊断用：把几层缩放都打出来，方便核对「纹章跟不跟人物一起缩放」
            float gs = _sprite != null && IsInstanceValid(_sprite) ? _sprite.GlobalScale.X : 0f;
            float ps = this.GlobalScale.X;
            MainFile.Logger.Info(
                $"[JinMod] 纹章显示：{(hakumen ? "白面" : "琴恩")} {tex.GetWidth()}x{tex.GetHeight()}" +
                $" 基准缩放 {_baseScale:0.###} 立绘全局缩放 {gs:0.###} 本体全局缩放 {ps:0.###}" +
                $" 朝向 {(_crestFlipAtLaunch ? "左" : "右")}");
            _crestStartAt = NowSeconds();
            _crestSprite.Visible = true;
            ApplyCrestFrame(0.0);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 纹章特效启动失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>按已播放时长推进纹章动画；放完就隐藏。</summary>
    private void UpdateCrest()
    {
        if (_crestSprite == null || !IsInstanceValid(_crestSprite) || !_crestSprite.Visible) return;
        if (_crestStartAt < 0) return;

        ApplyCrestFrame(NowSeconds() - _crestStartAt);
    }

    private void ApplyCrestFrame(double t)
    {
        if (_crestSprite == null || !IsInstanceValid(_crestSprite)) return;

        CrestSettings cfg = _cfg.Crest;
        float fadeIn = Mathf.Max(0.01f, cfg.FadeIn);
        float hold = Mathf.Max(0f, cfg.Hold);
        float fadeOut = Mathf.Max(0.01f, cfg.FadeOut);
        float peak = Mathf.Clamp(cfg.Alpha, 0f, 1f);

        float alpha;
        float grow;

        if (t < fadeIn)
        {
            alpha = peak * (float)(t / fadeIn);
            grow = 1f;
        }
        else if (t < fadeIn + hold)
        {
            alpha = peak;
            grow = 1f;
        }
        else if (t < fadeIn + hold + fadeOut)
        {
            float p = (float)((t - fadeIn - hold) / fadeOut);
            alpha = peak * (1f - p);
            grow = Mathf.Lerp(1f, Mathf.Max(1f, cfg.ScaleEnd), p);
        }
        else
        {
            _crestSprite.Visible = false;
            _crestStartAt = -1;
            return;
        }

        // 缩放跟立绘同步：须佐形态等动作会把立绘整体放大（AnimScales），
        // 纹章必须乘同一个系数，否则人物变大而纹章不变。
        string anim = _sprite != null && IsInstanceValid(_sprite) ? _sprite.Animation.ToString() : string.Empty;
        float animScale = string.IsNullOrEmpty(anim) ? 1f : _cfg.ScaleFor(anim);
        float baseScale = _baseScale * animScale * cfg.Scale;
        _crestSprite.Scale = new Vector2(baseScale, baseScale) * grow;
        _crestSprite.Modulate = new Color(1f, 1f, 1f, alpha);
        // 纹章贴图**不镜像**（转身时保持原朝向），但位置要跟着翻过去
        _crestSprite.FlipH = false;

        // 位置：默认放在角色身体中段，跟着立绘的水平/竖直微调
        float yCenter = -TargetHeight * 0.5f;
        bool facingLeft = _sprite != null && IsInstanceValid(_sprite) && _sprite.FlipH;
        float offsetX = facingLeft ? -cfg.OffsetX : cfg.OffsetX;
        // 钉在「站姿位置」：演出里琴恩会瞬移（虚空刃雪风冲刺等），纹章不跟着走
        Vector2 local = new Vector2(offsetX, yCenter + cfg.OffsetY);
        local += _homePos - Position;
        _crestSprite.Position = local;
    }

    private void PlayOnce(string anim, bool restart = false, bool holdFinish = false, float speedScale = 1f)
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
            // 换动作了，上一个动作的随机抖动立即失效
            _flickering = false;
            _flickerAnim = "";
            _sprite.SpeedScale = Mathf.Max(0.05f, speedScale);
            _sprite.Play(anim);
            _sprite.Frame = 0;
            _lastFrame = -1;
            UpdateOffset();

            // 动作成功播放后触发对应语音（查 visuals.json → Voice.Lines）
            PlayVoice(anim);

            // 部分动作顺带放纹章（须佐形态入场时由 _crestSuppressJin 屏蔽琴恩纹章）
            if (_cfg.Crest.Anims != null && _cfg.Crest.Anims.Contains(anim) && !(_crestSuppressJin && !IsHakumenCrestAnim(anim)))
            {
                PlayCrest(false);
            }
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
    /// 回到待机。五闪那种「每段都 hold 住最后一帧」的连段演完之后用它收尾，
    /// 否则会一直停在收刀的最后一帧。
    /// </summary>
    public void PlayIdle() => PlayOnce("idle", restart: true);

    /// <summary>
    /// 统一计算并应用位置偏移：
    /// 基准 + 动作微调 + 逐帧微调 - 摆动补偿。
    /// </summary>
    private void UpdateOffset()
    {
        // 读进局部变量：字段在两次访问之间只要调用了别的方法，编译器就不再认为它是非空
        //（这正是之前那条 CS8602 的来源）。局部变量不受影响，也避免"检查完字段被改"的窗口。
        if (_sprite is not { } sprite || !IsInstanceValid(sprite)) return;

        string anim = sprite.Animation;
        int frame = sprite.Frame;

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
        if (!Mathf.IsEqualApprox(sprite.Scale.X, animScale))
        {
            sprite.Scale = new Vector2(animScale, animScale);
        }

        // 朝向以运行时为准（超载五闪每次穿身都要翻面），配置只决定初始朝向
        float flip = sprite.FlipH ? -1f : 1f;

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

        sprite.Offset = new Vector2(
            baseX + extra.X * flip - sway,
            _baseOffset.Y + canvasFixY + extra.Y);
    }

    // ---------- 超载残影实现 ----------

    /// <summary>
    /// 建对象池。残影只是同一个 Texture2D 的额外几个 Sprite2D：
    /// 不占显存，只多一点绘制。
    /// </summary>
    private void BuildGhostPool()
    {
        OverloadTrailSettings trail = _cfg.OverloadTrail;
        if (!trail.Enabled)
        {
            MainFile.Logger.Info("[JinMod] 超载残影：已关闭");
            return;
        }

        int count = Math.Clamp(trail.GhostCount, 1, 12);
        for (int i = 0; i < count; i++)
        {
            var ghost = new Sprite2D
            {
                Name = $"JinGhost{i}",
                Centered = false,
                Visible = false,
            };
            AddChild(ghost);

            // 默认画在主图「之上」：相邻两帧的身体几乎重合，画在背后会被当前帧整个盖住，
            // 看上去就像完全没有残影。想试背后的效果，把 visuals.json 的 DrawOnTop 改成 false。
            if (!trail.DrawOnTop)
            {
                MoveChild(ghost, 0);
            }

            _ghosts.Add(ghost);
            _ghostGen.Add(0);
        }

        MainFile.Logger.Info(
            $"[JinMod] 超载残影：{count} 层 / 逐层透明 ×{trail.AlphaStep:0.00} / 首层 {trail.SpawnAlpha:0.00}" +
            $" / {(trail.Additive ? "加法" : "半透明")} / {(trail.DrawOnTop ? "盖在主图上" : "在主图背后")}" +
            $" / {(trail.OnlyDuringOverload ? "仅超载" : "常开")}");
    }

    /// <summary>记下当前帧，作为下一次换帧时的那张「旧帧」。</summary>
    private void InitTrailSnapshot()
    {
        if (_sprite?.SpriteFrames is not { } frames) return;

        _trailAnim = _sprite.Animation;
        _trailFrame = _sprite.Frame;
        if (_trailFrame >= 0 && _trailFrame < frames.GetFrameCount(_trailAnim))
        {
            _trailTex = frames.GetFrameTexture(_trailAnim, _trailFrame);
        }
        _trailOffset = _sprite.Offset;
        _trailScale = _sprite.Scale;
        _trailFlip = _sprite.FlipH;
    }

    /// <summary>
    /// 每帧调用：发现换帧就把「上一帧」的样子留在画面上。
    /// 用轮询而不是 FrameChanged 信号，是为了保证能拿到上一帧的位移/缩放快照。
    /// </summary>
    private void ProcessTrail()
    {
        if (_ghosts.Count == 0) return;
        if (_sprite == null || !IsInstanceValid(_sprite)) return;
        if (_sprite.SpriteFrames is not { } frames) return;

        string anim = _sprite.Animation;
        int frame = _sprite.Frame;
        if (anim == _trailAnim && frame == _trailFrame) return;   // 还没换帧

        if (_trailTex != null && ShouldTrail(_trailAnim))
        {
            SpawnGhost(_trailTex, _trailOffset, _trailScale, _trailFlip);
        }

        _trailAnim = anim;
        _trailFrame = frame;
        if (frame >= 0 && frame < frames.GetFrameCount(anim))
        {
            _trailTex = frames.GetFrameTexture(anim, frame);
        }
        _trailOffset = _sprite.Offset;
        _trailScale = _sprite.Scale;
        _trailFlip = _sprite.FlipH;
    }

    /// <summary>
    /// 立刻清掉画面上所有残影，并把「上一帧」快照同步到当前帧。
    ///
    /// 用在五闪每次穿身换方向的那一帧：要求那一瞬间画面上只有当前这一帧，
    /// 不能压着上一侧留下的旧帧。同步快照是为了避免清完之后 ProcessTrail
    /// 又把清掉之前的旧帧当成「上一帧」重新拍出来。
    /// </summary>
    public void ClearTrail()
    {
        try
        {
            for (int i = 0; i < _ghosts.Count; i++)
            {
                if (IsInstanceValid(_ghosts[i])) _ghosts[i].Visible = false;
                if (i < _ghostGen.Count) _ghostGen[i] = 0;
            }

            if (_sprite != null && IsInstanceValid(_sprite) && _sprite.SpriteFrames is { } frames)
            {
                _trailAnim = _sprite.Animation;
                _trailFrame = _sprite.Frame;
                if (_trailFrame >= 0 && _trailFrame < frames.GetFrameCount(_trailAnim))
                {
                    _trailTex = frames.GetFrameTexture(_trailAnim, _trailFrame);
                }
                _trailOffset = _sprite.Offset;
                _trailScale = _sprite.Scale;
                _trailFlip = _sprite.FlipH;
            }

            // 从这里重新计间隔，保证换方向那一帧之后至少隔 MinInterval 才有新的残影
            _lastGhostAt = Time.GetTicksMsec() / 1000.0;
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 清理残影失败（已忽略）：{e.Message}");
        }
    }

    private bool ShouldTrail(string anim)
    {
        OverloadTrailSettings trail = _cfg.OverloadTrail;
        if (!trail.Enabled || _dead) return false;

        // 架势要求「同一时刻只有一帧」，这一段整段不出残影
        if (anim == "void_od_stance") return false;
        if (trail.OnlyDuringOverload)
        {
            bool overloaded = Entity != null && OverloadMechanics.IsOverloaded(Entity);
            if (!overloaded)
            {
                LogTrailSkip("当前不在超载状态");
                return false;
            }
        }

        if (trail.Anims.Count > 0 && !trail.Anims.Contains(anim))
        {
            return false;
        }

        return true;
    }

    private bool _skipLogged;

    /// <summary>残影没生成时，每种原因只记一次日志，方便排查。</summary>
    private void LogTrailSkip(string reason)
    {
        if (_skipLogged) return;
        _skipLogged = true;
        MainFile.Logger.Info($"[JinMod] 残影未生成：{reason}");
    }

    /// <summary>
    /// 把一个旧帧「拍」到画面上。不做逐帧淡出——透明度由「它是第几新的残影」直接决定，
    /// 这样 4 层之间是明确的阶梯，不会互相揉成一团，也不会闪。
    /// </summary>
    private void SpawnGhost(Texture2D tex, Vector2 offset, Vector2 scale, bool flip)
    {
        OverloadTrailSettings trail = _cfg.OverloadTrail;

        double now = Time.GetTicksMsec() / 1000.0;
        if (now - _lastGhostAt < trail.MinInterval) return;
        _lastGhostAt = now;

        int i = _ghostCursor;
        _ghostCursor = (_ghostCursor + 1) % _ghosts.Count;

        Sprite2D ghost = _ghosts[i];
        if (!IsInstanceValid(ghost)) return;

        ghost.Texture = tex;
        ghost.Offset = offset;
        ghost.Scale = scale;
        ghost.FlipH = flip;
        ghost.Position = Vector2.Zero;
        ghost.Material = trail.Additive ? AdditiveMaterial() : null;
        ghost.Visible = true;

        _ghostGen[i] = ++_trailGen;

        // 关键：按「年龄」重排绘制顺序 —— 新的帧必须盖在老的帧上面。
        // 槽位是循环复用的，如果不管树序，最新的那一层有时在下面、有时在上面，
        // 叠在一起的透明度关系每帧都变，看起来就是一闪一闪。
        if (trail.DrawOnTop)
        {
            MoveChild(ghost, GetChildCount() - 1);   // 最新的排到最后 = 画在最上面
        }
        else
        {
            MoveChild(ghost, _ghosts.Count - 1);     // 残影里最上面，但仍在主图之下
        }

        if (!_spawnLogged)
        {
            _spawnLogged = true;
            MainFile.Logger.Info(
                $"[JinMod] 残影首次生成：纹理 {(tex != null ? tex.GetSize().ToString() : "null")}" +
                $" / 偏移 ({offset.X:0},{offset.Y:0}) / 缩放 {scale.X:0.00}" +
                $" / 树上可见 {ghost.IsVisibleInTree()} / 屏幕位置 {ghost.GlobalPosition}");
        }

        _spawnCount++;
        if (_spawnCount % 60 == 0)
        {
            MainFile.Logger.Info($"[JinMod] 残影已生成 {_spawnCount} 次");
        }

        UpdateTrailAlphas();
    }

    /// <summary>
    /// 按「第几新」给每层定透明度：0 = 最新（最实），越老乘一次 AlphaStep。
    /// 如果动画停了（不再换帧），整组在 Lifetime 内淡掉，避免残影一直挂在画面上。
    /// </summary>
    private void UpdateTrailAlphas()
    {
        if (_ghosts.Count == 0) return;

        OverloadTrailSettings trail = _cfg.OverloadTrail;
        Color tint = ParseColor(trail.Tint);
        float first = Mathf.Clamp(trail.SpawnAlpha, 0f, 1f);
        float step = Mathf.Clamp(trail.AlphaStep, 0.05f, 0.95f);
        double stale = Mathf.Max(0.05f, trail.Lifetime);

        double sinceLast = Time.GetTicksMsec() / 1000.0 - _lastGhostAt;
        float staleScale = 1f;
        if (sinceLast > stale)
        {
            staleScale = Mathf.Max(0f, 1f - (float)((sinceLast - stale) / stale));
        }

        for (int i = 0; i < _ghosts.Count; i++)
        {
            Sprite2D ghost = _ghosts[i];
            if (!IsInstanceValid(ghost)) continue;

            int age = _trailGen - _ghostGen[i];
            float alpha = first * Mathf.Pow(step, age) * staleScale;

            if (age < 0 || alpha <= 0.01f)
            {
                if (ghost.Visible) ghost.Visible = false;
                continue;
            }

            ghost.Modulate = new Color(tint.R, tint.G, tint.B, alpha);
        }
    }

    private CanvasItemMaterial AdditiveMaterial()
    {
        return _additiveMat ??= new CanvasItemMaterial
        {
            BlendMode = CanvasItemMaterial.BlendModeEnum.Add,
        };
    }

    private static Color ParseColor(string hex)
    {
        try
        {
            return new Color(hex);
        }
        catch
        {
            return Colors.White;
        }
    }

    /// <summary>调试：立即播放某个动作。</summary>
    public void PlayDebug(string anim) => PlayOnce(anim, restart: true);    /// <summary>当前可用的动作名。</summary>
    public IEnumerable<string> AvailableAnimations
        => _sprite?.SpriteFrames?.GetAnimationNames() ?? Array.Empty<string>();

}
