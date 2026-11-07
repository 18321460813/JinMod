from PIL import Image, ImageDraw
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle", "glove"):
    frames = sorted(f for f in os.listdir(d) if f.startswith(tag))
    crops = []
    for f in frames:
        im = Image.open(os.path.join(d, f)).convert("RGBA")
        crops.append(im.crop((0, im.height-150, im.width, im.height)))
    W = crops[0].width
    sheet = Image.new("RGB", (W, (150+14)*len(crops)), (22,24,30))
    dr = ImageDraw.Draw(sheet)
    for i, c in enumerate(crops):
        y = i*(150+14)
        sheet.paste(c, (0, y+14), c)
        dr.text((4, y+1), f"{tag}_{i:02d}", fill=(255,220,120))
        dr.line([(W//2, y+14), (W//2, y+164)], fill=(255,80,80), width=1)
    sheet.save(rf"C:\dev\JinMod\art_src\reference\_feet2_{tag}.png")
    print(tag, sheet.size)