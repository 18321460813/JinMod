import io
p = r"C:\dev\JinMod\tools\make_overload_frames.py"
src = io.open(p, encoding="utf-8").read()

# 用互相关替代组件检测
helper = '''
def strip_mask(im, ratio=0.25):
    """取内容底部 ratio 区域的 alpha 二值图，用于互相关。"""
    bbox = im.getchannel("A").getbbox()
    if not bbox:
        return None, 0
    h = bbox[3] - bbox[1]
    y0 = max(bbox[1], bbox[3] - int(h * ratio))
    w, _ = im.size
    a = im.getchannel("A").load()
    rows = [[1 if a[x, y] >= 24 else 0 for x in range(w)] for y in range(y0, bbox[3])]
    return rows, w


def best_shift(ref, cur, search=80):
    rrows, rw = ref
    crows, cw = cur
    rows = min(len(rrows), len(crows))
    cols = min(rw, cw)
    best, best_score = 0, -1
    for s in range(-search, search + 1):
        total = 0
        for y in range(0, rows, 3):
            rr = rrows[y]; cr = crows[y]
            for x in range(0, cols, 3):
                if rr[x]:
                    nx = x + s
                    if 0 <= nx < cw and cr[nx]:
                        total += 1
        if total > best_score:
            best_score, best = total, s
    return best


def sole_center(im):
    bbox = im.getchannel("A").getbbox()
    if not bbox:
        return None
    w, _ = im.size
    a = im.getchannel("A").load()
    for y in range(bbox[3] - 1, max(bbox[1], bbox[3] - 40), -1):
        xs = [x for x in range(w) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2
    return None

'''
src = src.replace("def main() -> int:", helper + "def main() -> int:")

# 替换主循环里的对齐逻辑
start = src.index("    prev_x = None")
end = src.index("        canvas = Image.new(\"RGBA\", (canvas_w, canvas_h), (0, 0, 0, 0))")
new_loop = '''    # 载入并清理所有帧
    ims = [trim(clean(Image.open(p).convert("RGBA"))) for p in files]

    # 以第 0 帧脚部区域为基准做互相关对齐
    ref_rows, _ = strip_mask(ims[0])
    shifts = [0]
    for im in ims[1:]:
        rows, _ = strip_mask(im)
        shifts.append(best_shift((ref_rows, len(ref_rows[0]) if ref_rows else 0),
                                 (rows, len(rows[0]) if rows else 0)))

    # 第 0 帧的脚掌放到画布中心
    base_sole = sole_center(ims[0])
    for i, im in enumerate(ims):
        sw = int(round(im.width * scale))
        sh = int(round(im.height * scale))
        scaled = im.resize((sw, sh), Image.LANCZOS)

'''
src = src[:start] + new_loop + src[end:]

# 摆放公式：用 base_sole 与 shift
old_place = '''        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        if foot is None:
            x = (canvas_w - sw) // 2
            y = target_y - sh
        else:
            x = int(round(target_x - foot[0] * scale))
            y = int(round(target_y - foot[1] * scale))
        canvas.alpha_composite(scaled, (x, y))'''
new_place = '''        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        bbox = im.getchannel("A").getbbox()
        if base_sole is None:
            x = (canvas_w - sw) // 2
        else:
            x = int(round(target_x - (base_sole - shifts[i]) * scale))
        y = int(round(target_y - bbox[3] * scale))
        canvas.alpha_composite(scaled, (x, y))'''
assert old_place in src
src = src.replace(old_place, new_place)
src = src.replace('print(f"  overload_{i:02d}.png 源图右脚 x={None if foot is None else round(foot[0],1)}")',
                  'print(f"  overload_{i:02d}.png 位移={shifts[i]}")')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("correlation alignment installed")