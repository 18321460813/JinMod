import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

# 画布左右各留 40px 余量，避免二次校正把内容推到边缘
src = src.replace(
 "    canvas_w = int(round((maxx - minx + 8) * scale))",
 "    MARGIN = 40\n    canvas_w = int(round((maxx - minx + 8 + MARGIN * 2) * scale))")
src = src.replace(
 "            x = int(round((b[0] + dx - minx) * scale))",
 "            x = int(round((b[0] + dx - minx) * scale)) + int(round(MARGIN * scale))")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("margin added")