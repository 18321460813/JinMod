import io
p = r"C:\dev\JinMod\tools\make_anim_frames.py"
src = io.open(p, encoding="utf-8").read()

old = "    meta = {}\n    report = {}"
new = '''    # 先在画布上渲染 idle 首帧，确定"屏幕坐标"下的基准脚掌位置
    def render(im, dx):
        sw = int(round(im.width * scale))
        sh = int(round(im.height * scale))
        scaled = im.resize((sw, sh), Image.LANCZOS)
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        x = int(round((canvas_w - sw) / 2 + dx * scale))
        y = canvas_h - MARGIN - sh
        canvas.alpha_composite(scaled, (x, y))
        return canvas

    def canvas_sole(canvas):
        w_c, h_c = canvas.size
        acc = canvas.getchannel("A").load()
        for yy in range(h_c - 1, max(0, h_c - 40), -1):
            xs = [xx for xx in range(w_c) if acc[xx, yy] > 24]
            if xs:
                return (min(xs) + max(xs)) / 2
        return None

    first_tag, first_loop, first_entries = final[0]
    ref_sole_screen = canvas_sole(render(first_entries[0][0], first_entries[0][1]))
    print(f"基准脚掌（画布坐标）: {ref_sole_screen}")

    meta = {}
    report = {}'''
assert old in src
src = src.replace(old, new, 1)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("ok")