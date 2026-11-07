import io
p = r"C:\dev\JinMod\tools\sync_card_art.py"
src = io.open(p, encoding="utf-8").read()
src = src.replace('"""同步卡图：', 'r"""同步卡图：', 1)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("docstring -> raw")