import io
p = r"C:\dev\JinMod\tools\make_overload_frames.py"
src = io.open(p, encoding="utf-8").read()

# 若内容超出画布高度，按比例缩小这套动作（只影响 overload）
old = '''    min_x = min(px for _, _, px, _ in placed)'''
new = '''    # 内容可能比画布高（这套动作有跃起），必要时只对本动作等比缩小
    content_h0 = max(py + im.height for _, im, _, py in placed) - min(py for _, _, _, py in placed)
    limit = canvas_h - PAD
    if content_h0 > limit:
        shrink = limit / content_h0
        print(f"内容高 {content_h0} > 可用 {limit}，整体缩小到 {shrink:.3f}")
        scale2 = scale * shrink
        placed = []
        for name, img, src_canvas_w, xoff, yoff in frames:
            sw = int(round(img.width * scale2))
            sh = int(round(img.height * scale2))
            placed.append((name, img.resize((sw, sh), Image.LANCZOS),
                           int(round(xoff * scale2)), int(round(yoff * scale2))))

    min_x = min(px for _, _, px, _ in placed)'''
assert old in src
src = src.replace(old, new, 1)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("auto shrink added")