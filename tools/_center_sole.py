import io
p = r"C:\dev\JinMod\tools\make_anim_frames.py"
src = io.open(p, encoding="utf-8").read()
old = "    ref_sole_screen = canvas_sole(render(first_entries[0][0], first_entries[0][1]))"
new = "    # 让所有帧的脚掌都落在画布水平中心，这样精灵中心 = 角色位置\n    ref_sole_screen = canvas_w / 2"
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("sole centered on canvas")