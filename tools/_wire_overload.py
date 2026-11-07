import io

# 1) 配置：OverloadFps
p = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
src = io.open(p, encoding="utf-8").read()
if "OverloadFps" not in src:
    src = src.replace("    public float VictoryFps { get; set; } = 8f;",
                      "    public float VictoryFps { get; set; } = 8f;\n    public float OverloadFps { get; set; } = 12f;")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("OverloadFps added")

# 2) 动画列表 + 速度 + 对外方法
p2 = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p2, encoding="utf-8").read()
src = src.replace('"hit", "victory"];', '"hit", "victory", "overload"];')
src = src.replace('                "victory" => _cfg.VictoryFps,',
                  '                "victory" => _cfg.VictoryFps,\n                "overload" => _cfg.OverloadFps,')
if "PlayOverload" not in src:
    src = src.replace("    /// <summary>胜利结算动作（战斗结束时触发）。</summary>",
                      "    /// <summary>超载动作（打出超载绝刀时触发）。</summary>\n    public void PlayOverload() => PlayOnce(\"overload\", restart: true);\n\n    /// <summary>胜利结算动作（战斗结束时触发）。</summary>")
io.open(p2, "w", encoding="utf-8", newline="").write(src)
print("PlayOverload added:", "PlayOverload" in src)

# 3) 控制台加一项
p3 = r"C:\dev\JinMod\JinModCode\Console\JinAnimConsoleCmd.cs"
src = io.open(p3, encoding="utf-8").read()
src = src.replace('"hit", "victory"];', '"hit", "victory", "overload"];')
io.open(p3, "w", encoding="utf-8", newline="").write(src)
print("console updated")

# 4) 超载绝刀打出时触发
p4 = r"C:\dev\JinMod\JinModCode\Cards\OverloadBlade.cs"
src = io.open(p4, encoding="utf-8").read()
if "PlayOverload" not in src:
    if "using JinMod.JinModCode.Visuals;" not in src:
        src = src.replace("namespace JinMod.JinModCode.Cards;",
                          "using JinMod.JinModCode.Visuals;\n\nnamespace JinMod.JinModCode.Cards;")
    marker = "    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)"
    assert marker in src
    src = src.replace(marker, marker + "\n    {\n        PlayOverloadAnim();\n", 1)
    # 原有方法体的花括号要匹配：把原来紧跟的 "    {" 去掉一个
    src = src.replace("        PlayOverloadAnim();\n\n    {", "        PlayOverloadAnim();\n")
    helper = '''
    private static void PlayOverloadAnim()
    {
        try { JinAnimatedBody.Active?.PlayOverload(); } catch { }
    }

'''
    src = src.replace(marker + "\n    {", helper + marker)
io.open(p4, "w", encoding="utf-8", newline="").write(src)
print("OverloadBlade hooked")