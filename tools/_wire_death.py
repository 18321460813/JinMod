#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把「死亡」动作接进 JinAnimatedBody：加载、死亡触发、播完保持末帧。"""
import io

P = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(P, encoding="utf-8").read()

# 1) 死亡加入一次性动画
src = src.replace(
    'private static readonly string[] OneShots = ["glove", "guard", "crouch", "hit", "victory", "overload", "attack"];',
    'private static readonly string[] OneShots = ["glove", "guard", "crouch", "hit", "victory", "overload", "attack", "death"];')

# 2) 每套动作的帧数（原来统一 10 帧，超载 11/死亡 13 会被截断）
if "FrameCounts" not in src:
    src = src.replace(
        "    private const int FramesPerAnim = 10;",
        """    private const int FramesPerAnim = 10;

    private static readonly Dictionary<string, int> FrameCounts = new()
    {
        ["idle"] = 10, ["glove"] = 10, ["guard"] = 6, ["crouch"] = 6, ["hit"] = 6,
        ["victory"] = 9, ["overload"] = 11, ["attack"] = 6, ["death"] = 13,
    };""")

src = src.replace(
    '        AddFrames(frames, "idle", 10, _cfg.IdleFps, loop: true);',
    '        AddFrames(frames, "idle", FrameCount("idle"), _cfg.IdleFps, loop: true);')

src = src.replace(
    '                "attack" => _cfg.AttackFps,',
    '''                "attack" => _cfg.AttackFps,
                "death" => _cfg.DeathFps,''')

src = src.replace(
    '            AddFrames(frames, anim, FramesPerAnim, fps, loop: false);',
    '            AddFrames(frames, anim, FrameCount(anim), fps, loop: false);')

# 辅助方法
src = src.replace(
    "    private static void AddFrames(SpriteFrames frames, string anim, int count, float fps, bool loop)",
    """    private static int FrameCount(string anim)
        => FrameCounts.TryGetValue(anim, out int n) ? n : FramesPerAnim;

    private static void AddFrames(SpriteFrames frames, string anim, int count, float fps, bool loop)""")

# 3) 死亡状态字段 + 订阅死亡事件
if "_dead" not in src:
    src = src.replace(
        "    private float _baseScale = 1f;",
        "    private float _baseScale = 1f;\n    private bool _dead;")

    src = src.replace(
        "        MainFile.Logger.Info($\"[JinMod] 立绘就绪",
        """        if (Entity != null) Entity.Died += OnDied;
        MainFile.Logger.Info($"[JinMod] 立绘就绪""")

    src = src.replace(
        "    public void PlayHit() => PlayOnce(\"hit\", restart: true);",
        """    private void OnDied(Creature creature)
    {
        _dead = true;
        PlayOnce("death", restart: true);
        MainFile.Logger.Info("[JinMod] 死亡动作播放");
    }

    public void PlayHit() => PlayOnce("hit", restart: true);""")

# 4)_Process 里：死亡优先，播完停在末帧
src = src.replace(
    """        if (!_sprite.IsPlaying())
        {
            _sprite.Play("idle");
            Active = this;
            _idleTime = 0;
            _lastFrame = -1;
            UpdateOffset();
            return;
        }""",
    """        if (_dead)
        {
            if (!_sprite.SpriteFrames.HasAnimation("death"))
            {
                UpdateOffset();
                return;
            }

            if (_sprite.Animation != "death")
            {
                _sprite.Play("death");
            }
            else if (!_sprite.IsPlaying())
            {
                // 播完停在最后一帧（尸体保持）
                _sprite.Frame = _sprite.SpriteFrames.GetFrameCount("death") - 1;
                _sprite.Pause();
            }

            UpdateOffset();
            return;
        }

        if (!_sprite.IsPlaying())
        {
            _sprite.Play("idle");
            Active = this;
            _idleTime = 0;
            _lastFrame = -1;
            UpdateOffset();
            return;
        }""")

io.open(P, "w", encoding="utf-8", newline="").write(src)
print("JinAnimatedBody: 死亡动作已接入")

# 5) 配置项 DeathFps
P2 = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
s2 = io.open(P2, encoding="utf-8").read()
if "DeathFps" not in s2:
    s2 = s2.replace("    public float AttackFps { get; set; } = 16f;",
                    "    public float AttackFps { get; set; } = 16f;\n    public float DeathFps { get; set; } = 10f;")
    io.open(P2, "w", encoding="utf-8", newline="").write(s2)
    print("JinVisualSettings: 加入 DeathFps")

# 6) 控制台加 death
P3 = r"C:\dev\JinMod\JinModCode\Console\JinAnimConsoleCmd.cs"
s3 = io.open(P3, encoding="utf-8").read()
if '"death"' not in s3:
    s3 = s3.replace('"victory", "overload", "attack"];', '"victory", "overload", "attack", "death"];')
    io.open(P3, "w", encoding="utf-8", newline="").write(s3)
    print("控制台: 加入 death")
