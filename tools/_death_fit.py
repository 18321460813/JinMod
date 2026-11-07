import io
p = r"C:\dev\JinMod\tools\make_death_frames.py"
src = io.open(p, encoding="utf-8").read()

old = """    target_x = canvas_w / 2
    target_bottom = canvas_h - PAD

    for i, (img, xoff, yoff) in enumerate(frames):
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        scaled = img.resize((sw, sh), Image.LANCZOS)
        bbox = img.getchannel("A").getbbox()

        dx = (xoff - xoff0) * scale
        dy = (yoff - yoff0) * scale

        if sole0 is None or bbox is None:
            x, y = (canvas_w - sw) // 2, target_bottom - sh
        else:
            x = int(round(target_x - sole0 * scale + dx))
            y = int(round(target_bottom - bbox[3] * scale + dy))

        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        canvas.alpha_composite(scaled, (x, y))
        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"death_{i:02d}.png"))"""

new = """    # 先按原作相对位移算出所有帧的包围盒
    boxes = []
    for img, xoff, yoff in frames:
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        bbox = img.getchannel("A").getbbox()
        dx = (xoff - xoff0) * scale
        dy = (yoff - yoff0) * scale
        x = -sole0 * scale + dx
        y = -bbox[3] * scale + dy
        boxes.append((img, sw, sh, x, y))

    min_x = min(b[3] for b in boxes)
    max_x = max(b[3] + b[1] for b in boxes)
    min_y = min(b[4] for b in boxes)
    max_y = max(b[4] + b[2] for b in boxes)
    content_w = max_x - min_x
    content_h = max_y - min_y

    # 死亡动作会超出画布 → 整体缩放到能放下（只影响本动作）
    fit = min(1.0, (canvas_h - PAD * 2) / content_h)
    if fit < 0.999:
        print(f"内容高 {content_h:.0f} > 可用 {canvas_h - PAD*2}，整体缩放到 {fit:.3f}")
        new_boxes = []
        for img, _, _, x, y in boxes:
            sw = int(round(img.width * scale * fit))
            sh = int(round(img.height * scale * fit))
            new_boxes.append((img, sw, sh, x * fit, y * fit))
        boxes = new_boxes
        min_y *= fit
        max_y *= fit
        min_x *= fit
        max_x *= fit
        content_h *= fit

    tx = (canvas_w - (max_x - min_x)) / 2 - min_x
    ty = canvas_h - PAD - max_y

    for i, (img, sw, sh, x, y) in enumerate(boxes):
        scaled = img.resize((sw, sh), Image.LANCZOS)
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        canvas.alpha_composite(scaled, (int(round(x + tx)), int(round(y + ty))))
        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"death_{i:02d}.png"))"""

assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("生成器：已加入自动适配")