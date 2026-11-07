#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""卡牌清单：把伤害修正从「稀有」移到「先古」。"""
import io

p = r"C:\dev\JinMod\docs\卡牌清单.md"
lines = io.open(p, encoding="utf-8").read().split("\n")

out = []
for line in lines:
    if line.strip() == "| 稀有 | 伤害修正（能力） |":
        out.append("| 先古 | 伤害修正（能力，仅尘封魔典给） |")
        continue
    if line.strip().startswith("| 稀有 |") and "伤害修正" in line:
        out.append(line.replace("伤害修正", "").rstrip())
        continue
    out.append(line)

# 如果「稀有」这一行已空，直接删掉
final = []
for line in out:
    if line.strip() in ("| 稀有 |", "| 稀有 |  |"):
        continue
    final.append(line)

io.open(p, "w", encoding="utf-8", newline="").write("\n".join(final))
print("卡牌清单：稀有度分区已更新")
for line in final:
    if "先古" in line or "伤害修正" in line:
        print("  ", line.strip())
