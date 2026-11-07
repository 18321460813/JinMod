#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把伤害修正改成先古稀有度，并同步文档。"""
import io

# 1) 卡牌稀有度
p = r"C:\dev\JinMod\JinModCode\Cards\DamageCorrection.cs"
src = io.open(p, encoding="utf-8").read()
old = "public DamageCorrection() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)"
new = "public DamageCorrection() : base(1, CardType.Power, CardRarity.Ancient, TargetType.Self)"
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("DamageCorrection: Rare -> Ancient")

# 2) 文档：卡牌清单里改稀有度
doc = r"C:\dev\JinMod\docs\卡牌清单.md"
text = io.open(doc, encoding="utf-8").read()
import re
before = text
text = re.sub(r"(\|[^|\n]*伤害修正[^|\n]*\|)\s*(稀有|Rare)\s*(\|)",
              r"\1 先古 \3", text)
if text != before:
    io.open(doc, "w", encoding="utf-8", newline="").write(text)
    print("卡牌清单.md: 稀有度已更新")
else:
    # 打印相关行便于人工确认
    for line in before.splitlines():
        if "伤害修正" in line:
            print("  当前行:", line.strip())
