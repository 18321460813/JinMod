#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""重新提取「建筑师」对话：严格只取 THE_ARCHITECT 前缀。"""
import re

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
ANCHOR = 0x75810f33
PREFIX = "THE_ARCHITECT"

NAME = {
    "IRONCLAD": "铁甲战士",
    "SILENT": "静默猎手",
    "DEFECT": "故障机器人",
    "NECROBINDER": "亡灵契约师",
    "REGENT": "储君",
    "ANY": "通用（所有角色）",
}

with open(PCK, "rb") as fh:
    fh.seek(ANCHOR - 300000)
    txt = fh.read(900000).decode("utf-8", "ignore")

PAIR = re.compile(
    r'"(' + PREFIX + r'\.talk\.([A-Z_0-9]+)\.(\d+)-(\d+)r?\.(ancient|char|next))"\s*:\s*"((?:[^"\\]|\\.)*)"')

entries = {}
for m in PAIR.finditer(txt):
    entries[m.group(1)] = (m.group(2), int(m.group(3)), int(m.group(4)), m.group(5), m.group(6))

print(f"只匹配 {PREFIX}：{len(entries)} 条")

by_char = {}
for key, (char, g, l, kind, val) in entries.items():
    by_char.setdefault(char, {}).setdefault(g, {}).setdefault(l, {})[kind] = val

order = ["IRONCLAD", "SILENT", "DEFECT", "NECROBINDER", "REGENT", "ANY"]
chars = [c for c in order if c in by_char] + [c for c in sorted(by_char) if c not in order]

lines = ["# 建筑师对话（简体中文原文）", "",
         f"来源：`{PREFIX}.talk.*`，按角色与到访次数分组。", ""]
for char in chars:
    zh = NAME.get(char, char)
    lines.append(f"\n## {zh}")
    lines.append("")
    for g in sorted(by_char[char]):
        lines.append(f"\n### 第 {g + 1} 组")
        lines.append("")
        for l in sorted(by_char[char][g]):
            item = by_char[char][g][l]
            if "ancient" in item:
                lines.append(f"**建筑师**：{item['ancient']}")
                lines.append("")
            if "char" in item:
                lines.append(f"**{zh}**：{item['char']}")
                lines.append("")

open(r"C:\dev\JinMod\docs\建筑师对话原文.md", "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(f"角色块 {len(chars)} 个：{chars}")
print("\n".join(lines[:26]))
