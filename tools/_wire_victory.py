import io

# 1) 配置：新增 VictoryFps（缺省即可，不改 visuals.json）
p = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
src = io.open(p, encoding="utf-8").read()
if "VictoryFps" not in src:
    src = src.replace("    public float HitFps { get; set; } = 14f;",
                      "    public float HitFps { get; set; } = 14f;\n    public float VictoryFps { get; set; } = 8f;")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("VictoryFps added")

# 2) 动画列表加入 victory / 速度分支 / 战斗结束触发
p2 = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p2, encoding="utf-8").read()

src = src.replace('private static readonly string[] OneShots = ["glove", "guard", "crouch", "hit"];',
                  'private static readonly string[] OneShots = ["glove", "guard", "crouch", "hit", "victory"];')

src = src.replace('                "hit" => _cfg.HitFps,',
                  '                "hit" => _cfg.HitFps,\n                "victory" => _cfg.VictoryFps,')

# 订阅战斗结束
if "CombatEnded" not in src:
    if "using MegaCrit.Sts2.Core.Combat;" not in src:
        src = "using MegaCrit.Sts2.Core.Combat;\n" + src

    src = src.replace("        SubscribeEntityEvents();", "")  # 以防残留
    src = src.replace("        MainFile.Logger.Info($\"[JinMod] 立绘就绪",
                      "        CombatManager.Instance.CombatEnded += OnCombatEnded;\n        MainFile.Logger.Info($\"[JinMod] 立绘就绪")

    helper = '''    private void OnCombatEnded(CombatState state)
    {
        // 战斗结束时播放胜利动作
        PlayVictory();
    }

    /// <summary>胜利结算动作（战斗结束时触发）。</summary>
    public void PlayVictory() => PlayOnce("victory", restart: true);

'''
    src = src.replace("    private void PlayOnce(string anim, bool restart = false)", helper + "    private void PlayOnce(string anim, bool restart = false)")

    # 退出时取消订阅
    src = src.replace("    public override void _ExitTree()",
                      "    public override void _ExitTree()", 1)
    if "_ExitTree" in src:
        src = src.replace("        if (Active == this) Active = null;",
                          "        if (Active == this) Active = null;\n        if (CombatManager.Instance != null) CombatManager.Instance.CombatEnded -= OnCombatEnded;")
io.open(p2, "w", encoding="utf-8", newline="").write(src)
print("victory wired:", "PlayVictory" in src and "CombatEnded" in src)

# 3) 控制台指令加入 victory
p3 = r"C:\dev\JinMod\JinModCode\Console\JinAnimConsoleCmd.cs"
src = io.open(p3, encoding="utf-8").read()
src = src.replace('private static readonly string[] Actions = ["idle", "glove", "guard", "crouch", "hit"];',
                  'private static readonly string[] Actions = ["idle", "glove", "guard", "crouch", "hit", "victory"];')
io.open(p3, "w", encoding="utf-8", newline="").write(src)
print("console updated")