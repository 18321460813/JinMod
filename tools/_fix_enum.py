import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
src = io.open(p, encoding="utf-8").read()

src = src.replace(
"            if (n is CanvasItem ci && ci.ClipChildren)",
"            if (n is CanvasItem ci && ci.ClipChildren != CanvasItem.ClipChildrenMode.Disabled)")
src = src.replace(
"                ci.ClipChildren = false;",
"                ci.ClipChildren = CanvasItem.ClipChildrenMode.Disabled;")
src = src.replace(
'if (n is CanvasItem ci2) chain.Append("[clipChildren=").Append(ci2.ClipChildren).Append(\']\');',
'if (n is CanvasItem ci2) chain.Append("[clipChildren=").Append(ci2.ClipChildren).Append(\']\');')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("fixed enum usage")