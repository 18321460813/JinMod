import io
# 让代码默认值与当前配置完全一致（用户后来调过 overload）
p = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace('        ["overload"] = 1f,', '        ["overload"] = 1.1f,')
src = src.replace('        ["overload"] = O(0f, 0f),', '        ["overload"] = O(-100f, 0f),')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("defaults synced to current config")