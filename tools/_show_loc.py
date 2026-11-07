import json
for lang in ("zhs", "eng"):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\ancients.json"
    d = json.load(open(p, encoding="utf-8"))
    print(f"=== {lang}: {len(d)} 条 ===")
    for k in list(d)[:8]:
        print("  ", k, "=", repr(d[k])[:80])
    print()