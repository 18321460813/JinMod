import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

old = """            canvas.alpha_composite(scaled, (x, y))
            canvas.save(os.path.join(OUT, f"{tag}_{i:02d}.png"))"""
new = """            canvas.alpha_composite(scaled, (x, y))

            # 二次校正：在最终画布上再量一次脚掌中心，整数像素对齐
            if tag in ("idle", "glove"):
                w_c, h_c = canvas.size
                acc = canvas.getchannel("A").load()
                cur = None
                for yy in range(h_c - 1, max(0, h_c - 40), -1):
                    xs = [xx for xx in range(w_c) if acc[xx, yy] > 24]
                    if xs:
                        cur = (min(xs) + max(xs)) / 2
                        break
                if cur is not None:
                    fix = int(round(ref_canvas_sole - cur))
                    if fix != 0:
                        moved = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
                        moved.alpha_composite(canvas, (fix, 0))
                        canvas = moved

            canvas.save(os.path.join(OUT, f"{tag}_{i:02d}.png"))"""
assert old in src
src = src.replace(old, new)

# 计算参考脚掌位置（idle 首帧渲染后的位置）
anchor = """    offsets = {}
    for tag, loop, pairs in placed:"""
new_anchor = """    # 先渲染 idle 首帧，记下它的脚掌位置作为参考
    ref_canvas_sole = None

    offsets = {}
    for tag, loop, pairs in placed:"""
assert anchor in src
src = src.replace(anchor, new_anchor)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("two-pass correction added")