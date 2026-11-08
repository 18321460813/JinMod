import io, json, os

PAIRS = [
    ("重制一名敌人冻结所需的冰寒阈值", "重置一名敌人冻结所需的冰寒阈值"),
    ("重制所有敌人冻结所需的冰寒阈值", "重置所有敌人冻结所需的冰寒阈值"),
]

ROOT = r"C:\dev\JinMod"
TARGETS = [
    r"JinMod\localization\zhs\cards.json",
    r"docs\卡牌清单.md",
    r"docs\如月琴恩-设计导图.md",
    r"docs\如月琴恩-设计导图.mm",
]

for rel in TARGETS:
    p = os.path.join(ROOT, rel)
    if not os.path.exists(p):
        print(f"跳过（不存在）: {rel}")
        continue
    t = io.open(p, encoding="utf-8").read()
    n = 0
    for a, b in PAIRS:
        n += t.count(a)
        t = t.replace(a, b)
    if n:
        io.open(p, "w", encoding="utf-8", newline="").write(t)
    print(f"{rel}: 替换 {n} 处")

# 校验
d = json.loads(io.open(os.path.join(ROOT, r"JinMod\localization\zhs\cards.json"), encoding="utf-8").read())
print("\n快速取消卡面:", d["JINMOD-QUICK_CANCEL.description"])