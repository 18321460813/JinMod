import os
from PIL import Image
d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def strip(im):
    w, h = im.size
    a = im.getchannel("A").load()
    y0 = int(h * 0.55)
    return [[1 if a[x,y] >= 24 else 0 for x in range(w)] for y in range(y0, h)], w

def shift_between(ref, cur, search=90):
    rrows, rw = ref; crows, cw = cur
    rows = min(len(rrows), len(crows)); cols = min(rw, cw)
    best, best_score = 0, -1
    for s in range(-search, search+1):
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

for tag in ("idle","glove"):
    files = sorted(f for f in os.listdir(d) if f.startswith(tag+"_"))
    ims = [Image.open(os.path.join(d,f)).convert("RGBA") for f in files]
    ref = strip(ims[0])
    rel = [shift_between(ref, strip(im), 40) for im in ims]
    print(f"{tag}: 生成帧之间残余位移 {rel}  最大 {max(abs(x) for x in rel)}px")