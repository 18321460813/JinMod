#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从游戏简体中文块里找出原版角色的中文名（用于替换英文 ID）。"""
import re

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
ANCHOR = 0x75810f33          # 之前定位到的简体中文块

with open(PCK, "rb") as fh:
    fh.seek(ANCHOR - 300000)
    txt = fh.read(900000).decode("utf-8", "ignore")

# 找角色标题类键
pats = [
    r'"(?:CHARACTER|CHARACTERS|CHAR)\.([A-Z_]+)\.title"\s*:\s*"([^"]+)"',
    r'"([A-Z_]+)\.(?:name|title)"\s*:\s*"([^"]+)"',
]
found = {}
for pat in pats:
    for m in re.finditer(pat, txt):
        key, val = m.group(1), m.group(2)
        if len(val) <= 12 and not val.isascii():
            found.setdefault(key, val)

for k in ("IRONCLAD", "SILENT", "DEFECT", "NECROBINDER", "REGENT", "ANY"):
    print(f"  {k:12} → {found.get(k, '（未找到）')}")

print(f"\n共找到 {len(found)} 个可能是角色名的键，样本：")
for k, v in list(found.items())[:15]:
    print(f"  {k:16} {v}")
