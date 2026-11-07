from PIL import Image
import os

d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def sole_center(im):
    w, h = im.size
    a = im.getchannel("A").load()
    ys = [y for y in range(h-1, max(0, h-40), -1) if any(a[x,y] > 24 for x in range(w))]
    if not ys: return None
    y = ys[0]
    xs = [x for x in range(w) if a[x,y] > 24]
    return (min(xs)+max(xs))/2

for tag in ("idle", "glove"):
    vals = []
    for f in sorted(f for f in os.listdir(d) if f.startswith(tag)):
        im = Image.open(os.path.join(d,f)).convert("RGBA")
        vals.append(round(sole_center(im),1))
    print(f"{tag} 生成帧脚掌中心: {vals}")
    print(f"   摆幅 {max(vals)-min(vals):.1f}px")