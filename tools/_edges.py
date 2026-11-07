from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle","glove","guard","crouch","hit"):
    fs = sorted(f for f in os.listdir(d) if f.startswith(tag+"_"))
    info = []
    for f in fs:
        im = Image.open(os.path.join(d,f)).convert("RGBA")
        bb = im.getchannel("A").getbbox()
        info.append((bb[0], bb[2], im.width))
    print(f"{tag:7} 左={min(i[0] for i in info)} 右={max(i[1] for i in info)} 画布宽={info[0][2]}  右边距={info[0][2]-max(i[1] for i in info)}")