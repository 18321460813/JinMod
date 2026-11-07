import io
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace("    private void OnCombatEnded(MegaCrit.Sts2.Core.Nodes.Rooms.CombatRoom room)",
                  "    private void OnCombatEnded(object room)")
io.open(p, "w", encoding="utf-8", newline="").write(src)