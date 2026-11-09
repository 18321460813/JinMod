import io, json

for lang in ("zhs", "eng"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    d = json.loads(io.open(p, encoding="utf-8").read())
    k = "JINMOD-MISFORTUNE_TO_FORTUNE.description"
    d[k] = d[k].replace("{Power:diff()}", "{MisfortuneToFortunePower:diff()}")
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")
    print(f"[{lang}] {d[k]}")