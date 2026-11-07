from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle","glove"):
    f = sorted(x for x in os.listdir(d) if x.startswith(tag))[0]
    im = Image.open(os.path.join(d,f)).convert("RGBA")
    bb = im.getchannel("A").getbbox()
    print(tag, im.size, "内容bbox:", bb)