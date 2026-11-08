import io, json

# 卡面文本
NEW_ZH = "令所有攻击牌获得 当身：额外对随机敌人造成{Damage:diff()}点伤害{StanceHits:diff()}次。"
NEW_EN = "All Attack cards gain Stance: deal an additional {Damage:diff()} damage to a random enemy {StanceHits:diff()} time(s)."

p = r"C:\dev\JinMod\JinMod\localization\zhs\cards.json"
d = json.loads(io.open(p, encoding="utf-8").read())
print("旧卡面:", d.get("JINMOD-BLADE_DRAW_GUARD.description"))
d["JINMOD-BLADE_DRAW_GUARD.description"] = NEW_ZH
io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")

p2 = r"C:\dev\JinMod\JinMod\localization\eng\cards.json"
d2 = json.loads(io.open(p2, encoding="utf-8").read())
d2["JINMOD-BLADE_DRAW_GUARD.description"] = NEW_EN
io.open(p2, "w", encoding="utf-8", newline="").write(json.dumps(d2, ensure_ascii=False, indent=2) + "\n")
print("新卡面:", NEW_ZH)