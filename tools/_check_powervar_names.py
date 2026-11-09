import io, json
p = r"C:\dev\JinMod\JinMod\localization\zhs\cards.json"
d = json.loads(io.open(p, encoding="utf-8").read())
print("=== 已经在用 PowerVar 的卡面（确认命名规则）===")
for k in ("JINMOD-TAUNT.description", "JINMOD-BITTER_COLD.description",
          "JINMOD-FROSTBREAK.description", "JINMOD-THROW_BREAK.description",
          "JINMOD-MISFORTUNE_TO_FORTUNE.description"):
    print(f"  {k}: {d.get(k)}")