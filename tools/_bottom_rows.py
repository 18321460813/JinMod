from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
im = Image.open(os.path.join(d,"idle_00.png")).convert("RGBA")
w,h = im.size
a = im.getchannel("A").load()
print("底部 60 行每行像素范围（看最低点是靴子还是剑）:")
for y in range(h-60, h):
    xs = [x for x in range(w) if a[x,y] > 24]
    if xs:
        print(f"  y={y}: x {min(xs)}~{max(xs)}  像素数 {len(xs)}")