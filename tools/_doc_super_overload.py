#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""同步文档：新增「超级强的超载绝刀」先古卡。"""
import io

# 1) 卡牌清单：稀有度分区
P = r"C:\dev\JinMod\docs\卡牌清单.md"
text = io.open(P, encoding="utf-8").read()
old = "| 先古 | 伤害修正（能力，仅尘封魔典给） |"
new = "| 先古 | 伤害修正（能力，尘封魔典）· 超级强的超载绝刀（古老牙齿，由超载绝刀转化） |"
if old in text:
    text = text.replace(old, new)
    io.open(P, "w", encoding="utf-8", newline="\n").write(text)
    print("卡牌清单：稀有度分区已更新")
else:
    print("卡牌清单：未匹配（可能已改）")

# 2) 设计导图：超载绝刀下面补一行
P2 = r"C:\dev\JinMod\docs\如月琴恩-设计导图.md"
text2 = io.open(P2, encoding="utf-8").read()
old2 = "- 超载绝刀（初始）0c：保留，消耗。进入超载状态 2（3）回合 ✅"
new2 = ("- 超载绝刀（初始）0c：保留，消耗。进入超载状态 2（3）回合 ✅\n"
        "- 超级强的超载绝刀（先古）0c：固有，消耗。进入超载状态 3（4）回合，抽 3（4）张牌 ✅\n"
        "  - 获得方式：古老牙齿（把超载绝刀转化）")
if old2 in text2:
    text2 = text2.replace(old2, new2)
    io.open(P2, "w", encoding="utf-8", newline="\n").write(text2)
    print("设计导图：已加入先古卡")
else:
    print("设计导图：未匹配")

# 3) mm 导图
P3 = r"C:\dev\JinMod\docs\如月琴恩-设计导图.mm"
text3 = io.open(P3, encoding="utf-8").read()
old3 = '<node TEXT="超载绝刀（初始）0c：保留，消耗。进入超载状态 2（3）回合 ✅"/>'
new3 = (old3 + '\n            <node TEXT="超级强的超载绝刀（先古）0c：固有，消耗。进入超载状态 3（4）回合，抽 3（4）张牌 ✅"/>')
if old3 in text3:
    text3 = text3.replace(old3, new3)
    io.open(P3, "w", encoding="utf-8", newline="\n").write(text3)
    print("设计导图.mm：已加入先古卡")
else:
    print("设计导图.mm：未匹配")

# 4) 中英对照表
P4 = r"C:\dev\JinMod\docs\卡牌中英对照.md"
text4 = io.open(P4, encoding="utf-8").read()
old4 = "| 超载绝刀 | Overload Blade | `JINMOD-OVERLOAD_BLADE` | `overload_blade.png` | ✅ 卡池中 |"
new4 = (old4 + "\n| 超级强的超载绝刀 | Super Overload Blade | `JINMOD-SUPER_OVERLOAD_BLADE` | `super_overload_blade.png` | ✅ 先古卡（250×350 / 606×852） |")
if old4 in text4:
    text4 = text4.replace(old4, new4)
    io.open(P4, "w", encoding="utf-8", newline="\n").write(text4)
    print("中英对照表：已加入")
else:
    print("中英对照表：未匹配")
