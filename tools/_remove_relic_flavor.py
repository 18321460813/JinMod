#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""删除遗物风味文本（只删 flavor，保留机制描述）。"""
import io
import json

for lang in ("eng", "zhs"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\relics.json"
    with io.open(p, encoding="utf-8") as fh:
        obj = json.load(fh)
    removed = []
    for k in list(obj):
        if k.endswith(".flavor"):
            removed.append(k)
            del obj[k]
    with io.open(p, "w", encoding="utf-8", newline="") as fh:
        fh.write(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")
    print(f"{lang}: 删除 {len(removed)} 条 flavor -> {removed}")

print("\n=== 中文 relics.json 现状 ===")
print(io.open(r"C:\dev\JinMod\JinMod\localization\zhs\relics.json", encoding="utf-8").read())
