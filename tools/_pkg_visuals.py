import io

# ---- A1: 打包脚本带上 visuals.json ----
p = r"C:\dev\JinMod\tools\打包.ps1"
src = io.open(p, encoding="utf-8-sig").read() if False else io.open(p, encoding="utf-8").read()
if "visuals.json" not in src:
    anchor = "# 测试说明"
    add = '''# 立绘参数（位置微调等），有就一起打包
$visuals = Join-Path $modsInGame 'visuals.json'
if (Test-Path $visuals) { Copy-Item $visuals (Join-Path $modDir 'visuals.json'); Write-Host "  + visuals.json" }

'''
    assert anchor in src
    src = src.replace(anchor, add + anchor, 1)
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("打包脚本已加入 visuals.json")

# ---- A2: 配置文件补 attack 条目（保持紧凑排版）----
p2 = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
cfg = io.open(p2, encoding="utf-8").read()

if '"attack"' not in cfg:
    cfg = cfg.replace('    "overload": 1\n', '    "overload": 1,\n    "attack": 1\n')
    cfg = cfg.replace('    "overload": { "X": 0, "Y": 0 }\n',
                      '    "overload": { "X": 0, "Y": 0 },\n    "attack": { "X": 0, "Y": 0 }\n')
    zeros6 = ", ".join(['{ "X": 0, "Y": 0 }'] * 6)
    # FrameOffsets 的 overload 行是本块最后一行，后面没有逗号
    cfg = cfg.replace('    "overload": [ { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 } ]\n',
                      '    "overload": [ { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 } ],\n    "attack": [ ' + zeros6 + ' ]\n')
    io.open(p2, "w", encoding="utf-8", newline="").write(cfg)
    print("visuals.json 已补 attack 条目")

import json
d = json.loads(io.open(p2, encoding="utf-8").read())
print("校验通过")
print("AnimOffsets:", list(d["AnimOffsets"].keys()))
print("AnimScales:", list(d["AnimScales"].keys()))
print("FrameOffsets:", {k: len(v) for k, v in d["FrameOffsets"].items()})
print("关键值 guard/crouch/hit:", d["AnimOffsets"]["guard"], d["AnimOffsets"]["crouch"], d["AnimOffsets"]["hit"])
print("crouch 帧偏移:", d["FrameOffsets"]["crouch"])