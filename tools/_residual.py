from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle", "glove"):
    frames = sorted(f for f in os.listdir(d) if f.startswith(tag))
    cs = []
    for f in frames:
        im = Image.open(os.path.join(d,f)).convert("RGBA")
        bb = im.getchannel("A").getbbox()
        a = im.getchannel("A").load()
        sx = n = 0
        for y in range(bb[1], int(bb[1] + (bb[3]-bb[1])*0.6), 2):
            for x in range(bb[0], bb[2], 2):
                if a[x,y] > 24:
                    sx += x; n += 1
        cs.append(sx/n if n else 0)
    print(f"{tag}: 上半身质心 x = {[round(c,1) for c in cs]}")
    print(f"      摆幅 {max(cs)-min(cs):.1f}px")