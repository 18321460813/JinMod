import io
P = r"C:\dev\JinMod\docs\卡牌清单.md"
t = io.open(P, encoding="utf-8").read().splitlines()
start = None
for i, l in enumerate(t):
    if l.strip().startswith("## 能力"):
        start = i
        break
print("=== 能力区（含后 6 行）===")
for i in range(start, min(len(t), start + 22)):
    print(f"{i+1:4}| {t[i]}")