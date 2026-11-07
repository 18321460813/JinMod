#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""修正笔误：不放 → 不妨（特兹卡塔拉第 3 组）。"""
import io
import json

FIX = ("不放", "不妨")
TARGET_FILES = [
    r"C:\dev\JinMod\JinMod\localization\zhs\ancients.json",
    r"C:\dev\JinMod\JinMod\localization\eng\ancients.json",
    r"C:\dev\JinMod\tools\jin_dialogues.json",
]

for p in TARGET_FILES:
    with io.open(p, encoding="utf-8") as fh:
        text = fh.read()
    if FIX[0] not in text:
        print(f"{p.split(chr(92))[-1]}: 没有找到「{FIX[0]}」")
        continue
    n = text.count(FIX[0])
    text = text.replace(FIX[0], FIX[1])
    io.open(p, "w", encoding="utf-8", newline="").write(text)
    print(f"{p.split(chr(92))[-1]}: 替换 {n} 处")

# 校验
d = json.loads(io.open(TARGET_FILES[0], encoding="utf-8").read())
for k, v in d.items():
    if "不妨" in v:
        print("\n现在的内容：")
        print(f"  {k}\n  {v!r}")
