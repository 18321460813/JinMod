import io
p = r"C:\dev\JinMod\JinModCode\Cards\ContinuityChange.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace(", skipVisuals: true);", ");")
src = src.replace("        // 用官方移牌接口：它会同时更新牌堆归属、战斗状态登记和界面\n        // （直接改 pile 内部列表会漏掉这些，牌会“消失”）",
                  "        // 用官方移牌接口：它会同时更新牌堆归属、战斗状态登记和界面\n        // 注意：不要传 skipVisuals，否则界面不会刷新（看起来像没效果）")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("已去掉 skipVisuals")