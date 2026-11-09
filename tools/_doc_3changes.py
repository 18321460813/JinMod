import io

# ---------- 设计导图 ----------
P = r"C:\dev\JinMod\docs\如月琴恩-设计导图.md"
t = io.open(P, encoding="utf-8").read()
repl = [
    ("- 裂冰 0c（罕见）：造成 4（7）点伤害。你每给予冰寒，就将这张牌放入你的手牌 ✅",
     "- 裂冰 0c（稀有）：造成 4（7）点伤害。你每给予冰寒，就将这张牌放入你的手牌 ✅"),
    ("- 转祸为福 1c （罕见）：在你的回合开始时，你每有一种不同的负面效果，就获得1（2）点格挡",
     "- 转祸为福 1c （罕见）：在你的回合开始时，你每有一种不同的负面效果，就获得1（2）点格挡 ✅"),
    ("- 兄岛 1c（稀有）：虚无；在每回合开始时获得1点能量，并将一张粘液添加到你的手牌中。升级：去掉虚无",
     "- 兄岛 1c（稀有）：虚无；在每回合开始时获得1点能量，并将一张粘液添加到你的手牌中。升级：去掉虚无 ✅"),
]
n = 0
for a, b in repl:
    if a in t:
        t = t.replace(a, b); n += 1
io.open(P, "w", encoding="utf-8", newline="\n").write(t)
print(f"设计导图：更新 {n} 处")

# ---------- 卡牌清单 ----------
P2 = r"C:\dev\JinMod\docs\卡牌清单.md"
t2 = io.open(P2, encoding="utf-8").read()
repl2 = [
    ("| 拔刀格挡 | 1c | 令所有攻击牌获得 当身：额外对随机敌人造成 4 点伤害 1 次 | ✅ |",
     "| 拔刀格挡 | 2（1）c | 令所有攻击牌获得 当身：额外对随机敌人造成 4 点伤害 1 次 | ✅ |"),
    ("| 裂冰 | 0c | 造成 4（7）点伤害。你每给予冰寒，就将这张牌放入你的手牌 | ✅ |",
     "| 裂冰 | 0c | 造成 4（7）点伤害。你每给予冰寒，就将这张牌放入你的手牌 | ✅ 稀有 |"),
]
n2 = 0
for a, b in repl2:
    if a in t2:
        t2 = t2.replace(a, b); n2 += 1

# 能力区：罕见末尾加转祸为福，稀有末尾加兄岛
anchor_unc = "| 拔刀格挡 | 2（1）c | 令所有攻击牌获得 当身：额外对随机敌人造成 4 点伤害 1 次 | ✅ |"
if anchor_unc in t2 and "转祸为福" not in t2:
    t2 = t2.replace(anchor_unc, anchor_unc + "\n| 转祸为福 | 1c | 在你的回合开始时，你每有一种不同的负面效果，就获得 1（2）点格挡（不受敏捷/脆弱影响） | ✅ |")
    n2 += 1

anchor_rare = "| 灼热冲爆 | 1c | 当身：获得 1（2）层缓冲 | ✅ |"
if anchor_rare in t2 and "兄岛" not in t2:
    t2 = t2.replace(anchor_rare, anchor_rare + "\n| 兄岛 | 1c | 虚无；在你的每回合开始时获得 1 点能量，并将一张粘液加入手牌。升级：去掉虚无 | ✅ |")
    n2 += 1

io.open(P2, "w", encoding="utf-8", newline="\n").write(t2)
print(f"卡牌清单：更新 {n2} 处")

# ---------- 中英对照 ----------
P3 = r"C:\dev\JinMod\docs\卡牌中英对照.md"
t3 = io.open(P3, encoding="utf-8").read()
add = ""
if "MISFORTUNE_TO_FORTUNE" not in t3:
    add += "\n| 转祸为福 | Misfortune Into Fortune | `JINMOD-MISFORTUNE_TO_FORTUNE` | `misfortune_to_fortune.png` | ✅ 卡池中 |"
if "XIONG_DAO" not in t3:
    add += "\n| 兄岛 | Xiong Dao | `JINMOD-XIONG_DAO` | `xiong_dao.png` | ✅ 卡池中 |"
if add:
    anchor = "| 诺宝片 | Nuobao Tablet | `JINMOD-NUOBAO_PIAN` | `nuobao_pian.png` | ✅ 卡池中 |"
    if anchor in t3:
        t3 = t3.replace(anchor, anchor + add)
        io.open(P3, "w", encoding="utf-8", newline="\n").write(t3)
        print("中英对照：已加入两行")