import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()
# ref_canvas_sole 需要在渲染循环开始前就确定：用第一张待机帧先渲一遍
old = """    for tag, loop, pairs in placed:
        centers = []"""
new = """    def render_frame(im, dx, dy, canvas_w, canvas_h):
        b = im.getchannel("A").getbbox()
        sw = int(round(im.width * scale))
        sh = int(round(im.height * scale))
        scaled = im.resize((sw, sh), Image.LANCZOS)
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        x = int(round((b[0] + dx - minx) * scale))
        y = int(round(canvas_h - (b[3] + dy) * scale))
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

    first = placed[0][2][0]
    ref_canvas_sole = canvas_sole(render_frame(first[0], first[1], first[2], canvas_w, canvas_h))
    print(f"参考脚掌位置（渲染后）：{ref_canvas_sole}")

    for tag, loop, pairs in placed:
        centers = []"""
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("ref anchor wired")