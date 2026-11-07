import io, json
for lang in ("eng", "zhs"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\relics.json"
    obj = json.loads(io.open(p, encoding="utf-8").read())
    for k in ("JINMOD-SUZANOO.flavor", "JINMOD-ORDER_POWER.flavor"):
        obj[k] = ""
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")
    print(lang, "flavor 置空")