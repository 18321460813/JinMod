from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
a = Image.open(os.path.join(d, "idle_00.png")).convert("RGBA")
b = Image.open(os.path.join(d, "glove_00.png")).convert("RGBA")
W = a.width + b.width + 30
H = max(a.height, b.height) + 20
sheet = Image.new("RGB", (W, H), (26,28,34))
sheet.paste(a, (10, 10), a)
sheet.paste(b, (a.width + 20, 10), b)
sheet.save(r"C:\dev\JinMod\art_src\reference\_anim_cmp.png")
print("对比:", a.size, b.size)