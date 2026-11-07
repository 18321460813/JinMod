import io
p = r"C:\dev\JinMod\tools\make_anim_frames.py"
src = io.open(p, encoding="utf-8").read()

# 画布尺寸改为：所有帧「缩放后 + 横向修正」的并集，再留边距
old = """    max_w = max(im.width for _, _, imgs in data for im in imgs)
    max_h = max(im.height for _, _, imgs in data for im in imgs)
    canvas_w = int(round(max_w * scale)) + 8
    canvas_h = int(round(max_h * scale)) + 8"""
new = """    max_h = max(im.height for _, _, imgs in data for im in imgs)
    # 宽度要覆盖「每帧缩放宽 + 横向修正量」的最坏情况
    worst_w = 0.0
    for tag, _, imgs in data:
        for im in imgs:
            s = sole_center(im)
            dx = 0.0 if s is None else abs(ref_sole - s)
            worst_w = max(worst_w, im.width * scale + dx * scale * 2)
    PAD = 30
    canvas_w = int(round(worst_w)) + PAD * 2
    canvas_h = int(round(max_h * scale)) + PAD * 2"""
assert old in src
src = src.replace(old, new)

# 摆放：以画布中心为基准（配合横向修正），底边留 PAD
src = src.replace("            y = canvas_h - MARGIN - sh", "            y = canvas_h - PAD - sh")
src = src.replace("            y = canvas_h - sh", "            y = canvas_h - PAD - sh")
src = src.replace("            x = int(round((canvas_w - sw) / 2 + dx * scale))", "            x = int(round((canvas_w - sw) / 2 + dx * scale))")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("canvas sizing fixed")