"""还原到「能完整显示」时期的帧排版：无外边距、内容居中、底边贴画布底。"""
import io
p = r"C:\dev\JinMod\tools\make_anim_frames.py"
src = io.open(p, encoding="utf-8").read()

src = src.replace("MARGIN = 24", "MARGIN = 0")

# 画布尺寸：并集 + 小余量
src = src.replace(
 "    canvas_w = int(round(max_w * scale)) + MARGIN * 2\n    canvas_h = int(round(max_h * scale)) + MARGIN * 2",
 "    canvas_w = int(round(max_w * scale)) + 8\n    canvas_h = int(round(max_h * scale)) + 8")
src = src.replace("            y = canvas_h - MARGIN - sh", "            y = canvas_h - sh")
src = src.replace("        y = canvas_h - MARGIN - sh", "        y = canvas_h - sh")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("generator restored")