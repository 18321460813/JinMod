import io, re, os

cards = {
    "MistSpear": "雾枪",
    "Slash": "斩击",
    "FrostwingBlade": "冰翔剑",
}
base = r"C:\dev\JinMod\JinModCode\Cards"
for name, cn in cards.items():
    p = os.path.join(base, name + ".cs")
    src = io.open(p, encoding="utf-8").read()
    if "CardTag.Strike" not in src:
        print(f"{cn}: 没有 Strike 标签")
        continue
    # 整行删掉
    src = re.sub(r"\n[ \t]*protected override HashSet<CardTag> CanonicalTags => \[CardTag\.Strike\];[ \t]*\n", "\n", src)
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print(f"{cn}({name}): 已移除 Strike 标签")