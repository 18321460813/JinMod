import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

old_start = src.index("    # idle / glove 用逐帧互相关钉脚")
old_end = src.index("    boxes = []", old_start)

new = '''    # idle / glove：逐帧用「脚掌中心」钉脚（直接用最终会被肉眼看到的那个量）
    def sole_center(im):
        w, h = im.size
        a = im.getchannel("A").load()
        for y in range(h - 1, max(0, h - 40), -1):
            xs = [x for x in range(w) if a[x, y] > 24]
            if xs:
                return (min(xs) + max(xs)) / 2
        return None

    placed = []
    ref_sole = sole_center(data[0][2][0])
    for tag, loop, imgs in data:
        if tag in ("idle", "glove"):
            pairs = []
            for im in imgs:
                s = sole_center(im)
                dx = 0.0 if s is None else ref_sole - s
                pairs.append((im, dx, 0.0))
            print(f"{tag}: {len(imgs)} 帧 脚掌={[sole_center(i) for i in imgs]}")
        else:
            pairs = [(im, 0.0, 0.0) for im in imgs]
            print(f"{tag}: {len(imgs)} 帧（原样）")
        placed.append((tag, loop, pairs))

'''
src = src[:old_start] + new + src[old_end:]
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("pin by sole center")