from PIL import Image
import glob, os

SRC = r"C:\dev\JinMod\art_src\reference\jin\actions"

def sole_center(im):
    """用最底部 6 行像素的横向范围中点作为「脚掌中心」，独立于互相关。"""
    w, h = im.size
    a = im.getchannel("A").load()
    ys = [y for y in range(h-1, max(0, h-40), -1) if any(a[x,y] > 24 for x in range(w))]
    if not ys: return None
    y = ys[0]
    xs = [x for x in range(w) if a[x,y] > 24]
    return (min(xs)+max(xs))/2

for prefix in ("jn000", "jn001"):
    print(f"\n=== {prefix} 原始帧脚掌中心 ===")
    vals = []
    for p in sorted(glob.glob(os.path.join(SRC, prefix + "_*.png"))):
        im = Image.open(p).convert("RGBA")
        c = sole_center(im)
        vals.append(None if c is None else round(c,1))
    print(vals)