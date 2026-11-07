import io, json, os

p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
d = json.loads(io.open(p, encoding="utf-8").read())

# 每套动作的帧数
counts = {"victory": 9, "overload": 11}

for name, n in counts.items():
    d.setdefault("AnimOffsets", {}).setdefault(name, {"X": 0, "Y": 0})
    if name not in d.get("FrameOffsets", {}):
        d.setdefault("FrameOffsets", {})[name] = [{"X": 0, "Y": 0} for _ in range(n)]

io.open(p, "w", encoding="utf-8", newline="").write(
    json.dumps(d, ensure_ascii=False, indent=2) + "\n")

# 校验
d2 = json.loads(io.open(p, encoding="utf-8").read())
print("AnimOffsets:", list(d2["AnimOffsets"].keys()))
print("FrameOffsets:", {k: len(v) for k, v in d2["FrameOffsets"].items()})