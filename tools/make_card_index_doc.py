#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成卡牌中英对照表文档。"""
import io
import json
import os

ROOT = r"C:\dev\JinMod"
CARDS_DIR = os.path.join(ROOT, r"JinModCode\Cards")

zh = json.loads(io.open(os.path.join(ROOT, r"JinMod\localization\zhs\cards.json"), encoding="utf-8").read())
en = json.loads(io.open(os.path.join(ROOT, r"JinMod\localization\eng\cards.json"), encoding="utf-8").read())

impl = {f[:-3] for f in os.listdir(CARDS_DIR)
        if f.endswith(".cs") and f != "JinModCard.cs"}

# 类名 -> ID 需要转换：StrikeJin -> STRIKE_JIN
def to_id(cls):
    out = []
    for i, ch in enumerate(cls):
        if ch.isupper() and i > 0:
            out.append("_")
        out.append(ch.upper())
    return "JINMOD-" + "".join(out)

rows = []
for key in zh:
    if not key.endswith(".title"):
        continue
    cid = key[:-6]
    rows.append((cid, zh[key], en.get(key, ""), cid.replace("JINMOD-", "").lower()))

def impl_of(cid):
    for cls in impl:
        if to_id(cls) == cid:
            return True
    return False

rows.sort(key=lambda r: (not impl_of(r[0]), r[1]))

lines = []
lines.append("# 卡牌中英对照表")
lines.append("")
lines.append("文件名 = 卡牌 ID 去掉 `JINMOD-` 前缀后全部小写。")
lines.append("")
lines.append("| 中文名 | 英文名 | 卡牌 ID | 卡图文件名 | 状态 |")
lines.append("|---|---|---|---|---|")
for cid, c, e, fn in rows:
    ok = "✅ 卡池中" if impl_of(cid) else "⚠️ 仅本地化"
    lines.append(f"| {c} | {e} | `{cid}` | `{fn}.png` | {ok} |")

lines.append("")
lines.append("## 说明")
lines.append("")
lines.append("- **✅ 卡池中**：游戏里能正常出现")
lines.append("- **⚠️ 仅本地化**：有文本但没写代码，游戏里不会出现（模板残留或计划中）")
lines.append("")
lines.append("## 卡面制作速查")
lines.append("")
lines.append("1. 把截图放进 `art_src\\inbox\\`")
lines.append("2. 双击根目录 `切图.cmd`，按提示输入卡图文件名（见上表最后一列，不含 `.png`）")
lines.append("3. 工具自动生成：")
lines.append("   - `JinMod\\images\\card_portraits\\<名字>.png`（250×190，小图）")
lines.append("   - `JinMod\\images\\card_portraits\\big\\<名字>.png`（1000×760，大图）")
lines.append("   - `art_src\\<名字>.psd`（1000×760 单层底图，可在 PS 里继续画）")
lines.append("4. 双击 `build.cmd` 编译部署 → 重启游戏查看")
lines.append("")
lines.append("规格与常见问题见 `docs\\卡面图片规格.md`。")

out = os.path.join(ROOT, r"docs\卡牌中英对照.md")
io.open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(f"已生成 {out}，共 {len(rows)} 行")
print(f"  卡池中 {sum(1 for r in rows if impl_of(r[0]))} 张，仅本地化 {sum(1 for r in rows if not impl_of(r[0]))} 张")
