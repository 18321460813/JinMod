from PIL import Image
import os
base = r"C:\dev\JinMod\JinMod\images\charui"
names = ["character_icon_char_name.png","map_marker_char_name.png","char_select_char_name.png","char_select_char_name_locked.png"]
sheet = Image.new("RGB", (128*4*2 + 60 + 132*2 + 20, 520), (30,30,34))
x = 20
for n in names[:2]:
    im = Image.open(os.path.join(base,n)).convert("RGBA").resize((128*4,128*4), Image.LANCZOS)
    sheet.paste(im,(x,20),im); x += 128*4 + 20
for n in names[2:]:
    im = Image.open(os.path.join(base,n)).convert("RGBA").resize((132*2,195*2), Image.LANCZOS)
    sheet.paste(im,(x,20),im); x += 132*2 + 20
out = r"C:\dev\JinMod\art_src\reference\_icon_preview.png"
sheet.save(out,"PNG")
print("ok", sheet.size)