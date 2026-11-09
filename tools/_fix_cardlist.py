import io
P = r"C:\dev\JinMod\docs\卡牌清单.md"
t = io.open(P, encoding="utf-8").read()

repl = [
    # 拔刀格挡：费用 1c → 2（1）c，并更新描述（已改为吃力量、次数叠加）
    ("| 拔刀格挡 | 1c | 所有没有当身的攻击牌获得**当身**：对随机敌人造成 4（6）点伤害（**不吃力量**，`Unpowered`；仍受敌方易伤影响） | ✅ |",
     "| 拔刀格挡 | 2（1）c | 令所有攻击牌获得**当身**：额外对随机敌人造成 4 点伤害 1 次（打出多张则次数叠加；吃力量与易伤） | ✅ |"),
]
n = 0
for a, b in repl:
    if a in t:
        t = t.replace(a, b); n += 1

# 罕见能力末尾加转祸为福
anchor = "| 冰封 | 2（1）c | 在你的回合开始时，给予所有敌人 1 层冰寒 | ✅ |"
if anchor in t and "转祸为福" not in t:
    t = t.replace(anchor, anchor + "\n| 转祸为福 | 1c | 在你的回合开始时，你每有一种不同的负面效果，就获得 1（2）点格挡（不受敏捷/脆弱影响） | ✅ |")
    n += 1

# 稀有 能力段不存在 → 在罕见段之后加一个稀有段
if "兄岛" not in t:
    marker = "| 转祸为福 | 1c |"
    idx = t.find(marker)
    if idx != -1:
        end = t.find("\n", t.find("\n", idx) + 1)
        block = "\n### 稀有\n| 卡名 | 费用 | 效果 | 状态 |\n|---|---|---|---|\n| 兄岛 | 1c | 虚无；在你的每回合开始时获得 1 点能量，并将一张粘液加入手牌。升级：去掉虚无 | ✅ |\n"
        t = t[:end] + block + t[end:]
        n += 1

io.open(P, "w", encoding="utf-8", newline="\n").write(t)
print(f"卡牌清单：更新 {n} 处")

# 校验
t2 = io.open(P, encoding="utf-8").read().splitlines()
start = next(i for i, l in enumerate(t2) if l.strip().startswith("## 能力"))
for i in range(start, min(len(t2), start + 22)):
    print(f"{i+1:4}| {t2[i]}")