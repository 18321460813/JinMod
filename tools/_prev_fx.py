from PIL import Image
p = r"C:\dev\JinMod\art_src\reference\jin\action_sheets\jnef611.png"
im = Image.open(p).convert("RGBA")
print("尺寸:", im.size)
scale = min(1.0, 2000 / max(im.size))
im2 = im.resize((int(im.width*scale), int(im.height*scale)), Image.LANCZOS)
bg = Image.new("RGB", im2.size, (14, 18, 34))
bg.paste(im2, (0,0), im2)
bg.save(r"C:\dev\JinMod\art_src\reference\_fx_sheet.png")
print("预览:", bg.size)