import io, json, re
P = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
text = io.open(P, encoding="utf-8").read()

# 把 death 的逐帧数组改成 9 项
zeros = ", ".join(['{ "X": 0, "Y": 0 }'] * 9)
text = re.sub(r'    "death": \[[^\]]*\]', '    "death": [ ' + zeros + ' ]', text, count=1)
io.open(P, "w", encoding="utf-8", newline="").write(text)

d = json.loads(io.open(P, encoding="utf-8").read())
print("FrameOffsets.death 帧数:", len(d["FrameOffsets"]["death"]))
print("DeathFps:", d.get("DeathFps"))