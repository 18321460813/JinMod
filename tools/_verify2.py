from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def sole(im, rows=6):
    w, h = im.size
    a = im.getchannel("A").load()
    for y in range(h - 1, max(0, h - rows), -1):
        xs = [x for x in range(w) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2
    return None

for tag in ("idle","glove","guard","crouch","hit"):
    fs = sorted(f for f in os.listdir(d) if f.startswith(tag + "_"))
    vals = [sole(Image.open(os.path.join(d, f)).convert("RGBA")) for f in fs]
    known = [v for v in vals if v is not None]
    print(f"{tag:7} 底部6行 {[None if v is None else round(v,1) for v in vals]} 摆幅 {round(max(known)-min(known),1) if known else 'n/a'}")