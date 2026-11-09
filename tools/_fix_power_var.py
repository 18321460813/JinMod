import io, json, re

for lang, old, new in (
    ("zhs", "{Power:diff()}", "{MisfortuneToFortunePower:diff()}"),
    ("eng", "{Power:diff()}", "{MisfortuneToFortunePower:diff()}"),
):
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    d = json.loads(io.open(p, encoding="utf-8").read())
    k = "JINMOD-MISFORTUNE_TO_FORTUNE.description"
    d[k] = d[k].replace(old, new)
    io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")
    print(f"[{lang}] {d[k]}")

# 全局扫描：所有卡面里出现的占位符
p = r"C:\dev\JinMod\JinMod\localization\zhs\cards.json"
d = json.loads(io.open(p, encoding="utf-8").read())
placeholders = set()
for k, v in d.items():
    if k.endswith(".description"):
        for m in re.finditer(r"\{([A-Za-z_][A-Za-z0-9_]*)[:}]", v):
            placeholders.add(m.group(1))
print("\n=== 所有卡面占位符 ===")
print("  " + ", ".join(sorted(placeholders)))