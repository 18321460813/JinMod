#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 5 张新卡的卡面文本改成设计导图里的原话。"""
import io
import json

NEW = {
    "SNOWFLAKE_DUST": {
        "zhs": "造成{Damage:diff()}点伤害3X次。如果敌人有冻结状态，每次攻击造成的伤害增加2点。",
        "eng": "Deal {Damage:diff()} damage 3X times. If the enemy is Frozen, each attack deals 2 additional damage.",
    },
    "MOONLIT_ICE_PALACE": {
        "zhs": "超载：造成{Damage:diff()}点伤害{Hits:diff()}次，每有一次攻击造成的伤害未被格挡，就给予1层冰寒。结束你的超载状态。",
        "eng": "Overload: Deal {Damage:diff()} damage {Hits:diff()} times. For each attack whose damage is not blocked, apply 1 Chill. End your Overload.",
    },
    "ICE_WING_MOON_CRY": {
        "zhs": "热气值50：造成{Damage:diff()}点伤害。本场战斗中每对该名敌人施加过1层冰寒，这张牌就额外造成1次伤害。",
        "eng": "Heat 50: Deal {Damage:diff()} damage. This combat, for each Chill applied to that enemy, this card deals 1 additional time.",
    },
    "QUICK_CANCEL": {
        "zhs": "热气值50：重制一名敌人冻结所需的冰寒阈值。",
        "eng": "Heat 50: Reset the Chill threshold required to Freeze an enemy.",
    },
    "CONTINUITY_CHANGE": {
        "zhs": "交换你的弃牌堆和抽牌堆。",
        "eng": "Swap your discard pile and draw pile.",
    },
}

for lang in ("zhs", "eng"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    obj = json.loads(io.open(p, encoding="utf-8").read())
    for cid, txt in NEW.items():
        old = obj.get(f"JINMOD-{cid}.description", "")
        obj[f"JINMOD-{cid}.description"] = txt[lang]
        if old != txt[lang]:
            print(f"[{lang}] {cid}\n   旧: {old}\n   新: {txt[lang]}")
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")

# 卡牌清单同步成设计稿措辞
DOC = r"C:\dev\JinMod\docs\卡牌清单.md"
t = io.open(DOC, encoding="utf-8").read()
rows = [
    ("| 雪华尘 | Xc | 造成 2（3）点伤害，共 3X 次。若目标有冻结，每次伤害 +2 | ✅ |",
     "| 雪华尘 | Xc | 造成 2（3）点伤害 3X 次。如果敌人有冻结状态，每次攻击造成的伤害增加 2 点 | ✅ |"),
    ("| 月下冰楼 | 2c | 消耗；**超载**：造成 6 点伤害 3（4）次，每有一段伤害未被格挡给予 1 层冰寒。结束你的超载状态 | ✅ |",
     "| 月下冰楼 | 2c | 消耗；**超载**：造成 6 点伤害 3（4）次，每有一次攻击造成的伤害未被格挡，就给予 1 层冰寒。结束你的超载状态 | ✅ |"),
    ("| 冰翼月鸣 | 1c | 保留；热气值50：造成 8（11）点伤害。本场战斗中对目标每累计施加过 1 层冰寒，额外造成 1 次伤害 | ✅ |",
     "| 冰翼月鸣 | 1c | 保留；热气值50：造成 8（11）点伤害。本场战斗中每对该名敌人施加过 1 层冰寒，这张牌就额外造成 1 次伤害 | ✅ |"),
    ("| 快速取消 | 0c | 消耗；热气值50：重置一名敌人冻结所需的冰寒阈值。升级：对全体敌人生效 | ✅ |",
     "| 快速取消 | 0c | 消耗；热气值50：重制一名敌人冻结所需的冰寒阈值。升级：重制所有敌人冻结所需的冰寒阈值 | ✅ |"),
    ("| 连续变换 | 0c | 交换你的弃牌堆和抽牌堆（保持各自顺序，不洗牌）。升级：获得保留 | ✅ |",
     "| 连续变换 | 0c | 交换你的弃牌堆和抽牌堆。升级：获得保留 | ✅ |"),
]
n = 0
for a, b in rows:
    if a in t:
        t = t.replace(a, b)
        n += 1
io.open(DOC, "w", encoding="utf-8", newline="\n").write(t)
print(f"\n卡牌清单：更新 {n} 行")
