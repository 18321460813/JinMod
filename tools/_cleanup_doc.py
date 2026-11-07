import io
p = r"C:\dev\JinMod\docs\测试指令.md"
text = io.open(p, encoding="utf-8").read()
marker = "## 冻结特效（怪物冰块）"
if marker in text:
    idx = text.find(marker)
    # 往前找到分隔线
    head = text.rfind("---", 0, idx)
    text = text[:head].rstrip() + "\n"
    io.open(p, "w", encoding="utf-8", newline="").write(text)
    print("测试指令.md：已移除冻结特效章节")
else:
    print("测试指令.md：没有该章节")