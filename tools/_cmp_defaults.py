import io, json, re

cfg = json.loads(io.open(r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json", encoding="utf-8").read())
code = io.open(r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs", encoding="utf-8").read()

print("--- 单值参数 ---")
for key in ("SizeMultiplier","IdleFps","GloveFps","GuardFps","HitFps","VictoryFps","OverloadFps","AttackFps","GloveInterval","SwayBlend"):
    m = re.search(key + r" \{ get; set; \} = ([0-9.]+)f;", code)
    cv = m.group(1) if m else "?"
    print(f"  {key:16} 代码={cv:6} 配置={cfg.get(key)}")

print("--- 动作整体偏移 ---")
for k, v in cfg["AnimOffsets"].items():
    pat = r'\["' + re.escape(k) + r'"\] = O\((-?[0-9.]+)f, (-?[0-9.]+)f\)'
    m = re.search(pat, code)
    cv = f"({m.group(1)},{m.group(2)})" if m else "?"
    print(f"  {k:9} 代码={cv:14} 配置=({v['X']},{v['Y']})")

print("--- 缩放 ---")
for k, v in cfg["AnimScales"].items():
    pat = r'\["' + re.escape(k) + r'"\] = ([0-9.]+)f'
    m = re.search(pat, code)
    cv = m.group(1) if m else "?"
    print(f"  {k:9} 代码={cv:5} 配置={v}")