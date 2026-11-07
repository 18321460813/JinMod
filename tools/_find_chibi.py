#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在 Gallery 里查找各角色的 Q 版（art_chibi）图片。"""
import glob
import os
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

GAL = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Gallery"

hits = []
for p in sorted(glob.glob(os.path.join(GAL, "*.pac"))):
    try:
        inner = unwrap(open(p, "rb").read())
        names = [n for n, _ in iter_fpac(inner)]
    except Exception:
        continue
    chibi = [n for n in names if "chibi" in n.lower()]
    if chibi:
        hits.append((os.path.basename(p), chibi))

print(f"含 chibi 的包: {len(hits)}\n")
for pac, names in hits:
    print(f"  {pac}: {len(names)} 个")
    for n in names[:3]:
        print(f"     {n}")
    if len(names) > 3:
        print(f"     ... 共 {len(names)}")

# 汇总所有 chibi 文件名，找白面
allchibi = sorted({n for _, names in hits for n in names})
print(f"\n所有 chibi 文件 {len(allchibi)} 个，前 20:")
for n in allchibi[:20]:
    print("  ", n)
