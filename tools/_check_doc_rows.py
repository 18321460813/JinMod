import io
P = r"C:\dev\JinMod\docs\卡牌清单.md"
t = io.open(P, encoding="utf-8").read()
print("=== 拔刀格挡 / 裂冰 / 转祸为福 / 兄岛 的行 ===")
for line in t.splitlines():
    if any(k in line for k in ("拔刀格挡", "裂冰", "转祸为福", "兄岛")):
        print("  " + line)