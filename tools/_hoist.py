import io
p = r"C:\dev\JinMod\tools\make_anim_frames.py"
src = io.open(p, encoding="utf-8").read()

# 把 ref_sole 的定义提前到画布计算之前
src = src.replace("    ref_sole = sole_center(idle[0])\n", "")
src = src.replace("    max_h = max(im.height for _, _, imgs in data for im in imgs)",
                  "    ref_sole = sole_center(idle[0])\n    max_h = max(im.height for _, _, imgs in data for im in imgs)")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("ref_sole hoisted")