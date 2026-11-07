from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for n in ("idle_00.png", "hit_00.png"):
    im = Image.open(os.path.join(d, n)).convert("RGBA")
    w,h = im.size
    print(n, im.size, "角像素:", [im.getpixel(p) for p in [(0,0),(w-1,0),(0,h-1),(w-1,h-1)]])
    bb = im.getchannel("A").getbbox()
    print("   内容bbox:", bb, " 内容高度:", bb[3]-bb[1])
    # 保存预览
    bg = Image.new("RGB", im.size, (40,40,48))
    bg.paste(im,(0,0),im)
    bg.save(rf"C:\dev\JinMod\art_src\reference\_chk_{n}")