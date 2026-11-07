from PIL import Image
import os
src = r"C:\dev\JinMod\art_src\reference\jin\action_sheets\jn407.png"
im = Image.open(src).convert("RGBA")
print("原尺寸:", im.size)
# 压到长边 2000 以内
scale = 2000 / max(im.size)
im2 = im.resize((int(im.width*scale), int(im.height*scale)), Image.LANCZOS)
bg = Image.new("RGB", im2.size, (32,34,40))
bg.paste(im2, (0,0), im2)
out = r"C:\dev\JinMod\art_src\reference\_sheet_preview.png"
bg.save(out,"PNG")
print("预览:", out, bg.size)