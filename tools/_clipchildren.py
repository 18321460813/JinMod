import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
src = io.open(p, encoding="utf-8").read()

old = """        // 诊断：打印视觉节点祖先链，找出裁剪来源"""
new = """        // 关键：Node2D 也有 clip_children，会把子节点裁到自己的矩形内
        for (Node? n = __instance; n != null; n = n.GetParent())
        {
            if (n is CanvasItem ci && ci.ClipChildren)
            {
                ci.ClipChildren = false;
                MainFile.Logger.Info("[JinMod] 关闭 clip_children: " + n.GetType().Name + ":" + n.Name);
            }
        }

        // 诊断：打印视觉节点祖先链，找出裁剪来源"""
assert old in src
src = src.replace(old, new, 1)

# 日志里加上 clip_children 状态
src = src.replace(
 'if (n is Control ctrl) chain.Append("[clip=").Append(ctrl.ClipContents).Append(",size=").Append(ctrl.Size).Append(\']\');',
 'if (n is CanvasItem ci2) chain.Append("[clipChildren=").Append(ci2.ClipChildren).Append(\']\');')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("clip_children handling added")