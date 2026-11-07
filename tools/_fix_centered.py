import io
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()

src = src.replace("            Centered = false,", "            Centered = true,")
src = src.replace("        _baseOffset = new Vector2(-size.X / 2f, -size.Y + _cfg.YOffset);",
                  "        // Centered=true 时，Offset 是相对中心的位移；(-h/2) 让底边落在节点原点\n        _baseOffset = new Vector2(0f, -size.Y / 2f + _cfg.YOffset);")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("Centered =", "Centered = true," in src)