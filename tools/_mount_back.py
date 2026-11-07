import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
src = io.open(p, encoding="utf-8").read()

old_start = src.index("        // 找战斗场景容器当父节点")
old_end = src.index("        float targetHeight = 320f;")
src = src[:old_start] + src[old_end:]

src = src.replace("""        host.AddChild(anim);
        anim.GlobalPosition = creature.GlobalPosition;""",
"""        __instance.AddChild(anim);
        anim.Position = Vector2.Zero;""")
src = src.replace('MainFile.Logger.Info("[JinMod] 立绘挂载: " + host.GetType().Name + ", 位置 " + anim.GlobalPosition);',
                  'MainFile.Logger.Info($"[JinMod] 立绘挂载于视觉节点，目标高 {targetHeight}");')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("mount restored to visuals node")