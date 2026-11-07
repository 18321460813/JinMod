from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def sole(im, rows=30):
    """从内容底部往上 30 行内，取像素横向范围中点。"""
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    w, h = im.size
    a = im.getchannel("A").load()
    for y in range(bb[3] - 1, max(bb[1], bb[3] - rows), -1):
        xs = [x for x in range(w) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2
    return None

for tag in ("idle","glove","guard","crouch","hit"):
    fs = sorted(f for f in os.listdir(d) if f.startswith(tag + "_"))
    vals = [sole(Image.open(os.path.join(d, f)).convert("RGBA")) for f in fs]
    known = [v for v in vals if v is not None]
    spread = round(max(known) - min(known), 1) if known else None
    print(f"{tag:7} 脚掌 {[None if v is None else round(v,1) for v in vals]}  摆幅 {spread}px")

# 竖向：内容底边是否一致
print()
for tag in ("idle","glove","guard","crouch","hit"):
    fs = sorted(f for f in os.listdir(d) if f.startswith(tag + "_"))
    bots = [Image.open(os.path.join(d, f)).convert("RGBA").getchannel("A").getbbox()[3] for f in fs]
    print(f"{tag:7} 内容底边 {bots}  摆幅 {max(bots)-min(bots)}px")