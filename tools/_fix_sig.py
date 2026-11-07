import io
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace("    private void OnCombatEnded(CombatState state)",
                  "    private void OnCombatEnded(MegaCrit.Sts2.Core.Nodes.Rooms.CombatRoom room)")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("signature fixed")