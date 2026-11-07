#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在 data 各目录里搜索包含 art_chibi 的 pac 文件。"""
import os
import sys

DATA = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data"
NEEDLE = b"art_chibi"

dirs = ["Gallery", "myroom", "library", "ETC", "Event", "Char", "itemshop",
        "lobbyobj", "CommandViewer", "Tutorial", "common"]

for d in dirs:
    root = os.path.join(DATA, d)
    if not os.path.isdir(root):
        continue
    found = []
    count = 0
    for base, _, files in os.walk(root):
        for f in files:
            p = os.path.join(base, f)
            try:
                size = os.path.getsize(p)
            except OSError:
                continue
            if size < 100 * 1024:
                continue
            count += 1
            try:
                with open(p, "rb") as fh:
                    head = fh.read(65536)
                    if NEEDLE in head:
                        found.append((p, size, "head"))
                        continue
                    # 剩下的部分也查一遍（限制读量）
                    fh.seek(0)
                    data = fh.read(min(size, 4 * 1024 * 1024))
                    if NEEDLE in data:
                        found.append((p, size, "body"))
            except OSError:
                pass
    print(f"{d}: 扫描 {count} 个文件，命中 {len(found)}")
    for p, size, where in found[:5]:
        print(f"   {os.path.relpath(p, DATA)}  {size/1024/1024:.1f} MB ({where})")
