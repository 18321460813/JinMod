import io
p = r"C:\dev\JinMod\JinModCode\Mechanics\ChillMechanics.cs"
src = io.open(p, encoding="utf-8").read()
src = src.replace("await ShatterIce.ReturnFromDiscard(choiceContext, applier.Player);",
                  "await ShatterIce.ReturnToHand(choiceContext, applier.Player);")
# 注释同步
src = src.replace("// 裂冰：每给予一次冰寒，就从弃牌堆回到手牌",
                  "// 裂冰：每给予一次冰寒，就从任意牌堆（抽牌/弃牌/消耗）回到手牌")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("ChillMechanics 已改为调用 ReturnToHand")