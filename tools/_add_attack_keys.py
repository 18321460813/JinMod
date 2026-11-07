import io, json
p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
lines = io.open(p, encoding="utf-8").read().split("\n")

out = []
for l in lines:
    s = l.strip()
    if s == '"overload": 1.1':
        out.append('    "overload": 1.1,')
        out.append('    "attack": 1')
        continue
    if s == '"overload": { "X": -100, "Y": 0 }':
        out.append('    "overload": { "X": -100, "Y": 0 },')
        out.append('    "attack": { "X": 0, "Y": 0 }')
        continue
    out.append(l)

text = "\n".join(out)
io.open(p, "w", encoding="utf-8", newline="").write(text)

d = json.loads(io.open(p, encoding="utf-8").read())
print("校验通过")
print("AnimScales:", d["AnimScales"])
print("AnimOffsets:", {k: v for k, v in d["AnimOffsets"].items()})
print("FrameOffsets 帧数:", {k: len(v) for k, v in d["FrameOffsets"].items()})