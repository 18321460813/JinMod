from PIL import Image
import os
d = r"C:\dev\JinMod\art_src\reference\_vid2"
files = sorted(f for f in os.listdir(d) if f.endswith(".png"))
print("帧:", len(files), "尺寸:", Image.open(os.path.join(d,files[0])).size)
# 拼 6 帧（间隔 12 帧）缩略图，看人物整体
pick = [files[i] for i in range(0, min(len(files), 132), 22)]
tiles = [Image.open(os.path.join(d,f)).convert("RGB") for f in pick]
tiles = [t.crop((250, 150, 900, 900)).resize((325, 375)) for t in tiles]
sheet = Image.new("RGB", (325*len(tiles), 375), (20,20,24))
for i,t in enumerate(tiles):
    sheet.paste(t, (i*325, 0))
sheet.save(r"C:\dev\JinMod\art_src\reference\_vid2_strip.png")
print("拼图:", sheet.size, pick)