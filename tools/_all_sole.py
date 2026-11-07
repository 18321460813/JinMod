from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def sole(im):
    w,h = im.size
    a = im.getchannel("A").load()
    for y in range(h-1, max(0,h-40), -1):
        xs = [x for x in range(w) if a[x,y] > 24]
        if xs: return (min(xs)+max(xs))/2
    return None

for tag in ("idle","glove","guard","crouch","hit"):
    files = sorted(f for f in os.listdir(d) if f.startswith(tag+"_"))
    if not files: continue
    vals = [round(sole(Image.open(os.path.join(d,f)).convert("RGBA")),1) for f in files]
    print(f"{tag:7} 脚掌: {vals}  摆幅 {max(vals)-min(vals):.1f}")