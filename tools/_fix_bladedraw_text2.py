import io, json

zh = "令所有攻击牌获得 当身：额外对随机敌人造成4点伤害1次。"
en = "All Attack cards gain Stance: deal an additional 4 damage to a random enemy 1 time."

for lang, txt in (("zhs", zh), ("eng", en)):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    d = json.loads(io.open(p, encoding="utf-8").read())
    d["JINMOD-BLADE_DRAW_GUARD.description"] = txt
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")

# 能力悬浮描述：显示层数（次数）
p = r"C:\dev\JinMod\JinMod\localization\zhs\powers.json"
d = json.loads(io.open(p, encoding="utf-8").read())
d["JINMOD-BLADE_DRAW_GUARD_POWER.smartDescription"] = "当身：额外对随机敌人造成{StanceDamage}点伤害{Amount}次。"
io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")

p = r"C:\dev\JinMod\JinMod\localization\eng\powers.json"
d = json.loads(io.open(p, encoding="utf-8").read())
d["JINMOD-BLADE_DRAW_GUARD_POWER.smartDescription"] = "Stance: deal an additional {StanceDamage} damage to a random enemy {Amount} time(s)."
io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")

print("卡面:", zh)
print("能力:", d["JINMOD-BLADE_DRAW_GUARD_POWER.smartDescription"])