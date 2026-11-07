#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""给 5 张新卡加中英本地化，并同步文档。"""
import io
import json

CARDS = {
    "SNOWFLAKE_DUST": {
        "zhs": ("雪华尘", "造成{Damage:diff()}点伤害，共 3X 次。若目标有冻结，每次伤害 +2。"),
        "eng": ("Snowflake Dust", "Deal {Damage:diff()} damage 3X times. If the target is Frozen, each hit deals +2 damage."),
    },
    "MOONLIT_ICE_PALACE": {
        "zhs": ("月下冰楼", "超载：造成{Damage:diff()}点伤害{Hits:diff()}次，每有一段伤害未被格挡，就给予1层冰寒。结束你的超载状态。"),
        "eng": ("Moonlit Ice Palace", "Overload: Deal {Damage:diff()} damage {Hits:diff()} times. For each hit that is not blocked, apply 1 Chill. End your Overload."),
    },
    "ICE_WING_MOON_CRY": {
        "zhs": ("冰翼月鸣", "热气值50：造成{Damage:diff()}点伤害。本场战斗中对目标每累计施加过1层冰寒，就额外造成1次伤害。"),
        "eng": ("Ice Wing Moon Cry", "Heat 50: Deal {Damage:diff()} damage. Deal 1 additional time for each Chill applied to the target this combat."),
    },
    "QUICK_CANCEL": {
        "zhs": ("快速取消", "热气值50：重置一名敌人冻结所需的冰寒阈值。"),
        "eng": ("Quick Cancel", "Heat 50: Reset the Chill threshold required to Freeze an enemy."),
    },
    "CONTINUITY_CHANGE": {
        "zhs": ("连续变换", "交换你的弃牌堆和抽牌堆。"),
        "eng": ("Continuity Change", "Swap your discard pile and draw pile."),
    },
}

for lang in ("zhs", "eng"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    with io.open(p, encoding="utf-8") as fh:
        obj = json.load(fh)
    for cid, data in CARDS.items():
        title, desc = data[lang]
        obj[f"JINMOD-{cid}.title"] = title
        obj[f"JINMOD-{cid}.description"] = desc
    with io.open(p, "w", encoding="utf-8", newline="") as fh:
        fh.write(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")
    print(f"{lang}: 已加入 {len(CARDS)} 张卡的文本")

# ---- 文档同步 ----
DOC = r"C:\dev\JinMod\docs\如月琴恩-设计导图.md"
text = io.open(DOC, encoding="utf-8").read()
repl = [
    ("- 雪华尘 Xc：造成2（3）点伤害3x次。如果敌人有冻结状态，每次攻击造成的伤害增加2点。 ⬜",
     "- 雪华尘 Xc：造成2（3）点伤害3x次。如果敌人有冻结状态，每次攻击造成的伤害增加2点。 ✅"),
    ("- 月下冰楼 2c：消耗；超载：造成6点伤害3（4）次，每有一次攻击造成的伤害未被格挡，就给予1层冰寒。结束你的超载状态。",
     "- 月下冰楼 2c：消耗；超载：造成6点伤害3（4）次，每有一次攻击造成的伤害未被格挡，就给予1层冰寒。结束你的超载状态。 ✅"),
    ("- 冰翼月鸣 1c：保留；热气值50：造成8（11）点伤害。本场战斗中每对该名敌人施加过1层冰寒，这张牌就额外造成1次伤害。",
     "- 冰翼月鸣 1c：保留；热气值50：造成8（11）点伤害。本场战斗中每对该名敌人施加过1层冰寒，这张牌就额外造成1次伤害。 ✅"),
    ("- 快速取消 0c(稀有)：消耗；热气值50：重制一名敌人冻结所需的冰寒阈值。升级：重制所有敌人冻结所需的冰寒阈值 ⬜",
     "- 快速取消 0c(稀有)：消耗；热气值50：重制一名敌人冻结所需的冰寒阈值。升级：重制所有敌人冻结所需的冰寒阈值 ✅"),
    ("- 连续变换 0c（稀有）：交换你的弃牌堆和抽牌堆。升级：获得保留",
     "- 连续变换 0c（稀有）：交换你的弃牌堆和抽牌堆。升级：获得保留 ✅"),
]
changed = 0
for a, b in repl:
    if a in text:
        text = text.replace(a, b)
        changed += 1
io.open(DOC, "w", encoding="utf-8", newline="\n").write(text)
print(f"设计导图：更新 {changed} 处状态")

# mm
MM = r"C:\dev\JinMod\docs\如月琴恩-设计导图.mm"
t2 = io.open(MM, encoding="utf-8").read()
for a, b in [
    ("雪华尘 Xc：造成2（3）点伤害3x次。如果敌人有冻结状态，每次攻击造成的伤害增加2点。 ⬜",
     "雪华尘 Xc：造成2（3）点伤害3x次。如果敌人有冻结状态，每次攻击造成的伤害增加2点。 ✅"),
    ("快速取消 0c(稀有)：消耗；热气值50：重制一名敌人冻结所需的冰寒阈值。升级：重制所有敌人冻结所需的冰寒阈值 ⬜",
     "快速取消 0c(稀有)：消耗；热气值50：重制一名敌人冻结所需的冰寒阈值。升级：重制所有敌人冻结所需的冰寒阈值 ✅"),
]:
    t2 = t2.replace(a, b)
io.open(MM, "w", encoding="utf-8", newline="\n").write(t2)
print("设计导图.mm：已更新")
