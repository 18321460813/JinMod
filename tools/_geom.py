import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
src = io.open(p, encoding="utf-8").read()

marker = '        MainFile.Logger.Info("[JinMod] 已替换战斗立绘'
idx = src.find(marker)
assert idx > 0

inject = '''        // 一次性诊断：打印立绘几何信息与祖先 clip 状态
        Callable.From(() =>
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("精灵: pos=").Append(anim.GlobalPosition)
              .Append(" scale=").Append(anim.Scale)
              .Append(" children=").Append(anim.GetChildCount()).Append(" | ");
            for (Node? n = anim; n != null; n = n.GetParent())
            {
                sb.Append(n.GetType().Name).Append(':').Append(n.Name);
                if (n is CanvasItem ci)
                {
                    sb.Append("[clip=").Append(ci.ClipChildren).Append(']');
                }
                if (n is Control ctrl)
                {
                    sb.Append("[ctrl size=").Append(ctrl.Size).Append(" pos=").Append(ctrl.GlobalPosition).Append(']');
                }
                sb.Append(" <- ");
            }
            MainFile.Logger.Info("[JinMod] 几何诊断: " + sb);
        }).CallDeferred();

'''
src = src[:idx] + inject + src[idx:]
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("geometry diagnostics added")