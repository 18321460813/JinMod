import io, re
p = r"C:\dev\JinMod\tools\make_death_frames.py"
src = io.open(p, encoding="utf-8").read()

# 用「底边对齐 + 原作横向位移」替换整段摆放逻辑
start = src.index("    # 先按原作相对位移算出所有帧的包围盒")
end = src.index("    meta.setdefault(\"anims\", {})[\"death\"]")
new = '''    # 摆放：每帧底边对齐画布底线（不缩放，绝不超出画布）
    # 横向保留原作的位移趋势，起点用第 0 帧脚掌居中
    target_x = canvas_w / 2
    target_bottom = canvas_h - PAD

    for i, (img, xoff, yoff) in enumerate(frames):
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        scaled = img.resize((sw, sh), Image.LANCZOS)
        bbox = img.getchannel("A").getbbox()

        dx = (xoff - xoff0) * scale
        if sole0 is None or bbox is None:
            x = (canvas_w - sw) // 2
        else:
            x = int(round(target_x - sole0 * scale + dx))
        y = target_bottom - sh

        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        canvas.alpha_composite(scaled, (x, y))
        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"death_{i:02d}.png"))
        print(f"  帧 {i}: 画布位置 ({x},{y}) 尺寸 {sw}x{sh}")

'''
src = src[:start] + new + src[end:]
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("摆放逻辑已改为底边对齐")