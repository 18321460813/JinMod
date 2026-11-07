from PIL import Image
import os

src_dir = r"C:\dev\JinMod\art_src\reference\jin\effects"
out_dir = r"C:\dev\JinMod\art_src\reference\_fx_conv"
os.makedirs(out_dir, exist_ok=True)

def to_additive(im):
    im = im.convert("RGBA")
    px = im.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            lum = max(r, g, b)
            px[x, y] = (r, g, b, lum)
    return im

names = ["vrzan408_16z", "vrzan412_01", "vrzan414_01"]
rows = []
for n in names:
    p = os.path.join(src_dir, n + ".png")
    if not os.path.exists(p):
        print("缺:", n); continue
    im = Image.open(p)
    conv = to_additive(im)
    conv.save(os.path.join(out_dir, n + "_add.png"))
    rows.append((n, im, conv))
    print("转换:", n, im.size)

# 每行：原图 | 转换后（都叠在深色背景上）
tiles = []
for n, orig, conv in rows:
    tiles.append((orig, n + " 原图"))
    tiles.append((conv, n + " 转换"))

cell_w = max(t[0].width for t in tiles) + 20
cell_h = max(t[0].height for t in tiles) + 20
cols = 2
rows_n = (len(tiles) + cols - 1) // cols
sheet = Image.new("RGB", (cols * cell_w + 20, rows_n * cell_h + 20), (16, 18, 26))
for i, (im, _) in enumerate(tiles):
    x = 10 + (i % cols) * cell_w
    y = 10 + (i // cols) * cell_h
    sheet.paste(im, (x + (cell_w - im.width)//2, y + (cell_h - im.height)//2), im)
sheet.save(r"C:\dev\JinMod\art_src\reference\_zan_compare.png")
print("对比图:", sheet.size)