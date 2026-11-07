import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
src = io.open(p, encoding="utf-8").read()

marker = "        MainFile.Logger.Info(\"[JinMod] 已替换战斗立绘"
idx = src.find(marker)
assert idx > 0

inject = '''        // 记录并关闭祖先上的 clip_children（会按节点矩形裁剪子节点）
        for (Node? n = __instance; n != null; n = n.GetParent())
        {
            if (n is not CanvasItem ci) continue;
            var mode = ci.ClipChildren;
            if (mode != CanvasItem.ClipChildrenMode.Disabled)
            {
                MainFile.Logger.Info($"[JinMod] clip_children 原值={mode} 于 {n.GetType().Name}:{n.Name} -> 关闭");
                ci.ClipChildren = CanvasItem.ClipChildrenMode.Disabled;
            }
        }

'''
src = src[:idx] + inject + src[idx:]
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("clip handling re-added with logging")