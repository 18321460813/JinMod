#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""扫描游戏 pck，列出可复用的自带特效场景路径。"""
import re

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"

pat = re.compile(rb"res://[A-Za-z0-9_/\.]*(?:vfx|Vfx|VFX)[A-Za-z0-9_/\.]*\.(?:tscn|scn|tres)")
found = set()

with open(PCK, "rb") as fh:
    CH = 16 * 1024 * 1024
    prev = b""
    while True:
        chunk = fh.read(CH)
        if not chunk:
            break
        buf = prev + chunk
        for m in pat.finditer(buf):
            found.add(m.group().decode("utf-8", "ignore"))
            if len(found) > 400:
                break
        prev = buf[-256:]
        if len(found) > 400:
            break

items = sorted(found)
print(f"找到 {len(items)} 条特效相关资源路径\n")
for p in items[:60]:
    print("  ", p)
