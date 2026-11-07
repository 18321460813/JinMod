import io

# 1) 还原 JinAnimatedBody：Centered=false + Offset(-w/2, -h)
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace("            Centered = true,", "            Centered = false,")
src = src.replace(
 "        // Centered=true 时，Offset 是相对中心的位移；(-h/2) 让底边落在节点原点\n        _baseOffset = new Vector2(0f, -size.Y / 2f + _cfg.YOffset);",
 "        _baseOffset = new Vector2(-size.X / 2f, -size.Y + _cfg.YOffset);")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("body reverted:", "Centered = false," in src)

# 2) 还原补丁：去掉 clip_children 处理与 Bounds 改动
p2 = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
src = io.open(p2, encoding="utf-8").read()
start = src.find("        // 关键：Node2D 也有 clip_children")
if start < 0:
    start = src.find("        // 关键：Node2D")
end = src.find("        // 诊断：打印视觉节点祖先链")
if start >= 0 and end > start:
    src = src[:start] + src[end:]
io.open(p2, "w", encoding="utf-8", newline="").write(src)
print("patch cleaned:", "clip_children" not in src)