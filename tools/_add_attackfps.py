import io, json
p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
text = io.open(p, encoding="utf-8").read()
if '"AttackFps"' not in text:
    text = text.replace('  "OverloadFps": 12,', '  "OverloadFps": 12,\n  "AttackFps": 16,')
    io.open(p, "w", encoding="utf-8", newline="").write(text)
    print("配置已补 AttackFps")
d = json.loads(io.open(p, encoding="utf-8").read())
print("AttackFps =", d.get("AttackFps"))
print("所有键:", list(d.keys()))