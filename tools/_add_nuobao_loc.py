import io, json

DATA = {
    "NUOBAO_PIAN": {
        "zhs": ("诺宝片", "获得1点能量，获得25热气值，抽1张牌。"),
        "eng": ("Nuobao Tablet", "Gain 1 Energy. Gain 25 Heat. Draw 1 card."),
    },
}

for lang in ("zhs", "eng"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    d = json.loads(io.open(p, encoding="utf-8").read())
    for cid, data in DATA.items():
        title, desc = data[lang]
        d[f"JINMOD-{cid}.title"] = title
        d[f"JINMOD-{cid}.description"] = desc
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")
    print(f"{lang}: 已加入诺宝片")