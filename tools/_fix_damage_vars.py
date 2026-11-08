import io, json

UPDATES = {
    "ICE_FANG_BLADE": {
        "zhs": "热气值50：对所有敌人造成{Damage:diff()}点伤害，给予所有敌人2层冰寒。超载：额外对一名随机敌人造成{OverloadDamage:diff()}点伤害{OverloadHits}次。",
        "eng": "Heat 50: Deal {Damage:diff()} damage to ALL enemies and apply 2 Chill to ALL enemies. Overload: also deal {OverloadDamage:diff()} damage to a random enemy {OverloadHits} times.",
    },
    "BLADE_DRAW_GUARD": {
        "zhs": "令所有攻击牌获得 当身：额外对随机敌人造成{Damage:diff()}点伤害1次。",
        "eng": "All Attack cards gain Stance: deal an additional {Damage:diff()} damage to a random enemy 1 time.",
    },
}

for lang in ("zhs", "eng"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    d = json.loads(io.open(p, encoding="utf-8").read())
    for cid, txt in UPDATES.items():
        old = d[f"JINMOD-{cid}.description"]
        d[f"JINMOD-{cid}.description"] = txt[lang]
        print(f"[{lang}] {cid}\n   旧: {old}\n   新: {txt[lang]}")
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")