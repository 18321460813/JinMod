from PIL import Image, ImageDraw
import os
d = r"C:\dev\JinMod\art_src\reference\_vid2"
files = sorted(f for f in os.listdir(d) if f.endswith(".png"))
# 取 6 帧，裁同一块区域（含血条左侧 + 脚），叠在一起对比
pick = [files[i] for i in (2, 4, 12, 17, 27, 33)]
sheet = Image.new("RGB", (420, 200*len(pick)), (20,20,24))
dr = ImageDraw.Draw(sheet)
for i, f in enumerate(pick):
    im = Image.open(os.path.join(d,f)).convert("RGB")
    crop = im.crop((280, 480, 700, 660)).resize((420, 180))
    sheet.paste(crop, (0, i*200+18))
    dr.text((4, i*200+2), f, fill=(255,220,120))
sheet.save(r"C:\dev\JinMod\art_src\reference\_vid2_feet.png")
print(sheet.size)