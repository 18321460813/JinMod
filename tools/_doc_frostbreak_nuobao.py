import io

# ---------- 1) 设计导图 ----------
P = r"C:\dev\JinMod\docs\如月琴恩-设计导图.md"
t = io.open(P, encoding="utf-8").read()
repl = [
    ("- 冰天断华 0c（罕见）：消耗；热气值25：去除一名敌人所有格挡，给予 1（2）层冰寒和 1（2）层易伤 ✅",
     "- 冰天断华 0c（罕见）：消耗；热气值25：去除一名敌人所有格挡和人工制品，给予 1（2）层冰寒和 1（2）层易伤 ✅"),
    ("- 诺宝片 0c(稀有)：消耗；获得1点能量，获得25热气值，抽1张牌。升级：获得固有",
     "- 诺宝片 0c(稀有)：消耗；获得1点能量，获得25热气值，抽1张牌。升级：获得固有 ✅"),
]
n = 0
for a, b in repl:
    if a in t:
        t = t.replace(a, b); n += 1
io.open(P, "w", encoding="utf-8", newline="\n").write(t)
print(f"设计导图：更新 {n} 处")

# ---------- 2) 卡牌清单 ----------
P2 = r"C:\dev\JinMod\docs\卡牌清单.md"
t2 = io.open(P2, encoding="utf-8").read()
repl2 = [
    ("| 冰天断华 | 0c | 消耗；热气值25：去除一名敌人所有格挡，给予 1（2）层冰寒和 1（2）层脆弱 | ⬜ |",
     "| 冰天断华 | 0c | 消耗；热气值25：去除一名敌人所有格挡和人工制品，给予 1（2）层冰寒和 1（2）层易伤 | ✅ |"),
]
n2 = 0
for a, b in repl2:
    if a in t2:
        t2 = t2.replace(a, b); n2 += 1
# 稀有技能末尾追加诺宝片
anchor = "| 连续变换 | 0c | 交换你的弃牌堆和抽牌堆。升级：获得保留 | ✅ |"
if anchor in t2 and "诺宝片" not in t2:
    t2 = t2.replace(anchor, anchor + "\n| 诺宝片 | 0c | 消耗；获得 1 点能量，获得 25 热气值，抽 1 张牌。升级：获得固有 | ✅ |")
    n2 += 1
io.open(P2, "w", encoding="utf-8", newline="\n").write(t2)
print(f"卡牌清单：更新 {n2} 处")

# ---------- 3) 中英对照 ----------
P3 = r"C:\dev\JinMod\docs\卡牌中英对照.md"
t3 = io.open(P3, encoding="utf-8").read()
if "NUOBAO_PIAN" not in t3:
    a3 = "| 雪华尘 | Snowflake Dust | `JINMOD-SNOWFLAKE_DUST` | `snowflake_dust.png` | ✅ 卡池中 |"
    if a3 in t3:
        t3 = t3.replace(a3, a3 + "\n| 诺宝片 | Nuobao Tablet | `JINMOD-NUOBAO_PIAN` | `nuobao_pian.png` | ✅ 卡池中 |")
        io.open(P3, "w", encoding="utf-8", newline="\n").write(t3)
        print("中英对照：已加入诺宝片")
    else:
        print("中英对照：找不到锚点")