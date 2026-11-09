import io, json

NEW = {
    "MISFORTUNE_TO_FORTUNE": {
        "zhs": ("转祸为福", "在你的回合开始时，你每有一种不同的负面效果，就获得{Power:diff()}点格挡。"),
        "eng": ("Misfortune Into Fortune", "At the start of your turn, gain {Power:diff()} Block for each different debuff on you."),
        "power_zhs": ("转祸为福", "在你的回合开始时，你每有一种不同的负面效果，就获得{Amount}点格挡。"),
        "power_eng": ("Misfortune Into Fortune", "At the start of your turn, gain {Amount} Block for each different debuff on you."),
    },
    "XIONG_DAO": {
        "zhs": ("兄岛", "在你的每回合开始时，获得1点能量，并将一张粘液添加到你的手牌中。"),
        "eng": ("Xiong Dao", "At the start of each of your turns, gain 1 Energy and add a Slimed into your hand."),
        "power_zhs": ("兄岛", "在你的每回合开始时，获得{Amount}点能量，并将一张粘液添加到你的手牌中。"),
        "power_eng": ("Xiong Dao", "At the start of each of your turns, gain {Amount} Energy and add a Slimed into your hand."),
    },
}

for lang in ("zhs", "eng"):
    # 卡牌
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    d = json.loads(io.open(p, encoding="utf-8").read())
    for cid, data in NEW.items():
        title = data[lang][0]
        desc = data[lang][1]
        d[f"JINMOD-{cid}.title"] = title
        d[f"JINMOD-{cid}.description"] = desc
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")

    # 能力
    p2 = rf"C:\dev\JinMod\JinMod\localization\{lang}\powers.json"
    d2 = json.loads(io.open(p2, encoding="utf-8").read())
    d2[f"JINMOD-MISFORTUNE_TO_FORTUNE_POWER.title"] = NEW["MISFORTUNE_TO_FORTUNE"][f"power_{lang}"][0]
    d2[f"JINMOD-MISFORTUNE_TO_FORTUNE_POWER.description"] = NEW["MISFORTUNE_TO_FORTUNE"][f"power_{lang}"][1]
    d2[f"JINMOD-MISFORTUNE_TO_FORTUNE_POWER.smartDescription"] = NEW["MISFORTUNE_TO_FORTUNE"][f"power_{lang}"][1]
    d2[f"JINMOD-XIONG_DAO_POWER.title"] = NEW["XIONG_DAO"][f"power_{lang}"][0]
    d2[f"JINMOD-XIONG_DAO_POWER.description"] = NEW["XIONG_DAO"][f"power_{lang}"][1]
    d2[f"JINMOD-XIONG_DAO_POWER.smartDescription"] = NEW["XIONG_DAO"][f"power_{lang}"][1]
    io.open(p2, "w", encoding="utf-8", newline="").write(json.dumps(d2, ensure_ascii=False, indent=2) + "\n")
    print(f"{lang}: 已加入两张能力牌文本")