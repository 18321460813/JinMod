import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

# 恢复：idle/glove 逐帧钉脚（alpha 互相关），其余动作保持确定性排版
old = """    # 确定性排版：横向按内容包围盒左边缘对齐，纵向底边对齐（不做脚部检测）
    placed = []
    for tag, loop, imgs in data:
        pairs = [(im, 0.0, 0.0) for im in imgs]
        placed.append((tag, loop, pairs))
        print(f\"{tag}: {len(imgs)} 帧\")
"""
new = """    # idle / glove 用逐帧互相关钉脚（消除横向漂移）；其余动作保持原样
    def strip(im):
        w, h = im.size
        a = im.getchannel(\"A\").load()
        y0 = int(h * 0.55)
        return [[1 if a[x, y] >= 24 else 0 for x in range(w)] for y in range(y0, h)], w

    def shift_between(ref, cur, search=90):
        rrows, rw = ref
        crows, cw = cur
        rows = min(len(rrows), len(crows))
        cols = min(rw, cw)
        best, best_score = 0, -1
        for s in range(-search, search + 1):
            total = 0
            for y in range(0, rows, 3):
                rrow = rrows[y]; crow = crows[y]
                for x in range(0, cols, 3):
                    if rrow[x]:
                        nx = x + s
                        if 0 <= nx < cw and crow[nx]:
                            total += 1
            if total > best_score:
                best_score, best = total, s
        return best

    placed = []
    idle_ref = None
    for tag, loop, imgs in data:
        if tag in (\"idle\", \"glove\"):
            base = strip(imgs[0])
            if idle_ref is None:
                idle_ref = base
            # 跨动作对齐：把本动作首帧对到 idle 首帧
            cross = 0 if tag == \"idle\" else shift_between(idle_ref, base)
            shifts = [0]
            for im in imgs[1:]:
                shifts.append(shift_between(base, strip(im)))
            pairs = [(im, -s - cross, 0.0) for im, s in zip(imgs, shifts)]
            print(f\"{tag}: {len(imgs)} 帧 钉脚位移 {[-s - cross for s in shifts]}\")
        else:
            pairs = [(im, 0.0, 0.0) for im in imgs]
            print(f\"{tag}: {len(imgs)} 帧（原样排版）\")
        placed.append((tag, loop, pairs))
"""
assert old in src, "没找到待替换段落"
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("generator patched")