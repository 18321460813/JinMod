from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
frames = sorted(f for f in os.listdir(d) if f.startswith("idle"))[:4] + sorted(f for f in os.listdir(d) if f.startswith("glove"))[:4]
sheet = Image.new("RGB", (603*4, 714*2), (24,26,32))
for i, f in enumerate(frames):
    im = Image.open(os.path.join(d,f)).convert("RGBA")
    x = (i%4)*603; y = (i//4)*714
    sheet.paste(im, (x,y), im)
sheet.save(r"C:\dev\JinMod\art_src\reference\_anim_check.png")
print(sheet.size)