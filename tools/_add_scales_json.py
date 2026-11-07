import io, json
p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
src = io.open(p, encoding="utf-8").read()
if "AnimScales" not in src:
    src = src.replace('"AnimOffsets": {',
'''"_AnimScales": "每个动作的缩放倍率（1.0 = 默认，不动其它动作）",
  "AnimScales": {
    "idle": 1.0,
    "glove": 1.0,
    "guard": 1.0,
    "crouch": 1.0,
    "hit": 1.0,
    "victory": 1.0,
    "overload": 1.0
  },
  "AnimOffsets": {''')
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("visuals.json 已加入 AnimScales")
# 校验 JSON
json.loads(io.open(p, encoding="utf-8").read())
print("JSON 合法")