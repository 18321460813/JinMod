#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""核对：THE_ARCHITECT 的标题是什么、有哪些角色/存在有对话组。"""
import re

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
ANCHOR = 0x75810f33

with open(PCK, "rb") as fh:
    fh.seek(ANCHOR - 300000)
    txt = fh.read(900000).decode("utf-8", "ignore")

print("=== 1) THE_ARCHITECT 相关键 ===")
for m in re.finditer(r'"(THE_ARCHITECT\.[A-Za-z_]+)"\s*:\s*"([^"]*)"', txt):
    if ".talk." in m.group(1):
        continue
    print(f"  {m.group(1)} = {m.group(2)}")

print("\n=== 2) 名称里含「瓦库」或「建筑师」的键 ===")
for m in re.finditer(r'"([A-Za-z_0-9]+\.(?:title|name))"\s*:\s*"([^"]*)"', txt):
    if "瓦库" in m.group(2) or "建筑师" in m.group(2):
        print(f"  {m.group(1)} = {m.group(2)}")

print("\n=== 3) 所有带 .talk. 的前缀（谁有对话组）===")
prefixes = {}
for m in re.finditer(r'"([A-Z_0-9]+)\.talk\.([A-Z_0-9]+)\.(\d+)-(\d+)r?\.(ancient|char|next)"', txt):
    prefixes.setdefault(m.group(1), set()).add(m.group(2))
for k, v in sorted(prefixes.items()):
    print(f"  {k:16} 对话角色: {sorted(v)}")
