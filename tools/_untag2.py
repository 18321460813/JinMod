import io, re
p = r"C:\dev\JinMod\JinModCode\Cards\ThrowBreak.cs"
src = io.open(p, encoding="utf-8").read()
if "CardTag.Defend" not in src:
    print("拆投: 没有 Defend 标签")
else:
    src = re.sub(r"\n[ \t]*protected override HashSet<CardTag> CanonicalTags => \[CardTag\.Defend\];[ \t]*\n", "\n", src)
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("拆投: 已移除 Defend 标签")