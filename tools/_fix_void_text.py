import io, json

zh = "热气值50：获得一层无实体。热气值50+当身：额外对所有敌人造成{BigDamage:diff()}点伤害。热气值50+当身+超载：额外对所有敌人造成{SmallDamage:diff()}点伤害{SmallHits}次。"
en = "Heat 50: Gain 1 Intangible. Heat 50 + Stance: also deal {BigDamage:diff()} damage to ALL enemies. Heat 50 + Stance + Overload: also deal {SmallDamage:diff()} damage to ALL enemies {SmallHits} times."

for lang, txt in (("zhs", zh), ("eng", en)):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    d = json.loads(io.open(p, encoding="utf-8").read())
    print(f"[{lang}] 旧:", d["JINMOD-VOID_SNOWSTORM.description"][:60], "...")
    d["JINMOD-VOID_SNOWSTORM.description"] = txt
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")
print("新:", zh)