import io
p = r"C:\dev\JinMod\tools\make_overload_frames.py"
src = io.open(p, encoding="utf-8").read()

# 改为按原作 (xoff, yoff) 摆放，整体居中到画布
old_start = src.index("    # 首帧脚掌位置（作为水平基准）")
old_end = src.index("    meta.setdefault(\"anims\", {})")
new = '''    # 按原作 (xoff, yoff) 摆放：先算所有帧的包围盒，再整体居中
    placed = []
    for name, img, src_canvas_w, xoff, yoff in frames:
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        placed.append((name, img.resize((sw, sh), Image.LANCZOS),
                       int(round(xoff * scale)), int(round(yoff * scale))))

    min_x = min(px for _, _, px, _ in placed)
    min_y = min(py for _, _, _, py in placed)
    max_x = max(px + im.width for _, im, px, _ in placed)
    max_y = max(py + im.height for _, im, _, py in placed)
    content_w = max_x - min_x
    content_h = max_y - min_y

    tx = int(round((canvas_w - content_w) / 2 - min_x))
    ty = int(round((canvas_h - PAD - content_h) - min_y))
    print(f"整体位移 tx={tx} ty={ty}，内容 {content_w}x{content_h}")

    for i, (name, im, px, py) in enumerate(placed):
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        canvas.alpha_composite(im, (px + tx, py + ty))
        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"overload_{i:02d}.png"))

'''
src = src[:old_start] + new + src[old_end:]

# frames 元组补 yoff
src = src.replace("        frames.append((name, img, h1[3], h2[2]))",
                  "        frames.append((name, img, h1[3], h2[2], h2[3]))")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("authentic placement installed")