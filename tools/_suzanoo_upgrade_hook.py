#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""给须佐之男加 BaseLib 的升级替换钩子，并同步文档状态。"""
import io
import re

# 1) Suzanoo: GetUpgradeReplacement -> OrderPower
p = r"C:\dev\JinMod\JinModCode\Relics\Suzanoo.cs"
src = io.open(p, encoding="utf-8").read()
if "GetUpgradeReplacement" not in src:
    src = src.replace(
        "    public override RelicRarity Rarity => RelicRarity.Starter;",
        "    public override RelicRarity Rarity => RelicRarity.Starter;\n\n"
        "    /// <summary>先古版本：秩序之力。</summary>\n"
        "    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<OrderPower>();")
    if "using MegaCrit.Sts2.Core.Models;" not in src:
        src = "using MegaCrit.Sts2.Core.Models;\n" + src
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("Suzanoo: 已加入升级钩子")

# 2) 文档：秩序之力 状态 ⬜ -> ✅
docs = [
    r"C:\dev\JinMod\docs\卡牌清单.md",
    r"C:\dev\JinMod\docs\如月琴恩-设计导图.md",
]
for d in docs:
    text = io.open(d, encoding="utf-8").read()
    new = text.replace(
        "| 秩序之力 | Boss | 每打出 2 张牌，获得 25 点热气。拾取时失去「须佐之男」 | ⬜ |",
        "| 秩序之力 | 先古（Boss） | 每打出 2 张牌，获得 25 点热气。拾取时失去「须佐之男」 | ✅ |")
    new = new.replace(
        "- 秩序之力（Boss）：你每打出 2 张牌获得 25 点热气。拾取时失去须佐之男 ⬜",
        "- 秩序之力（先古）：你每打出 2 张牌获得 25 点热气。拾取时失去须佐之男 ✅")
    if new != text:
        io.open(d, "w", encoding="utf-8", newline="").write(new)
        print(f"{d.split(chr(92))[-1]}: 状态已更新")

# 3) mm 导图
mm = r"C:\dev\JinMod\docs\如月琴恩-设计导图.mm"
text = io.open(mm, encoding="utf-8").read()
new = text.replace(
    '<node TEXT="秩序之力（Boss）：你每打出 2 张牌获得 25 点热气。拾取时失去须佐之男 ⬜"/>',
    '<node TEXT="秩序之力（先古）：你每打出 2 张牌获得 25 点热气。拾取时失去须佐之男 ✅"/>')
if new != text:
    io.open(mm, "w", encoding="utf-8", newline="").write(new)
    print("设计导图.mm: 状态已更新")
