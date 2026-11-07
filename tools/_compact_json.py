import io, json

p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
d = json.loads(io.open(p, encoding="utf-8").read())

def num(v):
    # 整数值输出成 0 而不是 0.0
    if isinstance(v, float) and abs(v - int(v)) < 1e-9:
        return str(int(v))
    return str(v)

def anim_offset(o):
    return '{ "X": %s, "Y": %s }' % (num(o.get("X", 0)), num(o.get("Y", 0)))

L = []
L.append("{")
L.append('  "_说明": "改完保存，完全退出游戏后重启生效。数值单位是画布像素（1 屏幕像素 ≈ 2.2 单位）。",')
L.append('  "SizeMultiplier": %s,' % num(d.get("SizeMultiplier", 1.15)))
L.append('  "YOffset": %s,' % num(d.get("YOffset", 0)))
L.append('  "FlipHorizontal": %s,' % str(d.get("FlipHorizontal", False)).lower())
L.append('  "IdleFps": %s,' % num(d.get("IdleFps", 8)))
L.append('  "GloveFps": %s,' % num(d.get("GloveFps", 8)))
L.append('  "GuardFps": %s,' % num(d.get("GuardFps", 14)))
L.append('  "HitFps": %s,' % num(d.get("HitFps", 14)))
L.append('  "VictoryFps": %s,' % num(d.get("VictoryFps", 8)))
L.append('  "OverloadFps": %s,' % num(d.get("OverloadFps", 12)))
L.append('  "GloveInterval": %s,' % num(d.get("GloveInterval", 9)))
L.append('  "SwayBlend": %s,' % num(d.get("SwayBlend", 0)))
L.append('')
L.append('  "_AnimScales": "每个动作的缩放倍率（1.0 = 默认，不影响其它动作）",')
L.append('  "AnimScales": {')
scales = d.get("AnimScales", {})
names = list(scales.keys())
for i, k in enumerate(names):
    tail = "," if i < len(names) - 1 else ""
    L.append('    "%s": %s%s' % (k, num(scales[k]), tail))
L.append("  },")
L.append('')
L.append('  "_AnimOffsets": "整个动作的整体位移（X 正数向右，Y 正数向下）",')
L.append('  "AnimOffsets": {')
offs = d.get("AnimOffsets", {})
names = list(offs.keys())
for i, k in enumerate(names):
    tail = "," if i < len(names) - 1 else ""
    L.append('    "%s": %s%s' % (k, anim_offset(offs[k]), tail))
L.append("  },")
L.append('')
L.append('  "_FrameOffsets": "逐帧位移：数组第 i 项 = 第 i 帧，叠加在 AnimOffsets 之上",')
L.append('  "FrameOffsets": {')
frames = d.get("FrameOffsets", {})
names = list(frames.keys())
for i, k in enumerate(names):
    tail = "," if i < len(names) - 1 else ""
    items = ", ".join(anim_offset(o) for o in frames[k])
    L.append('    "%s": [ %s ]%s' % (k, items, tail))
L.append("  }")
L.append("}")

out = "\n".join(L) + "\n"
io.open(p, "w", encoding="utf-8", newline="\n").write(out)

# 校验
d2 = json.loads(io.open(p, encoding="utf-8").read())
print("JSON 合法；行数:", out.count("\n"))
print("AnimOffsets:", list(d2["AnimOffsets"].keys()))
print("FrameOffsets 帧数:", {k: len(v) for k, v in d2["FrameOffsets"].items()})