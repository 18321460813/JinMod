import io, re
p = r"C:\dev\JinMod\JinModCode\Cards\OverloadBlade.cs"
src = io.open(p, encoding="utf-8").read()

# 修好被破坏的方法体
bad = re.search(r"    protected override async Task OnPlay\(PlayerChoiceContext choiceContext, CardPlay cardPlay\)\s*\n\s*PlayOverloadAnim\(\);", src)
if bad:
    src = src.replace(bad.group(0), """    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        PlayOverloadAnim();
""")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("method body fixed")