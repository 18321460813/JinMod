from PIL import Image, ImageDraw
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("glove", "idle"):
    frames = sorted(f for f in os.listdir(d) if f.startswith(tag))
    crops = []
    for f in frames:
        im = Image.open(os.path.join(d, f)).convert("RGBA")
        crops.append(im.crop((0, im.height-200, im.width, im.height)))
    W = crops[0].width
    sheet = Image.new("RGB", (W, (200+16)*len(crops)), (22,24,30))
    dr = ImageDraw.Draw(sheet)
    for i, c in enumerate(crops):
        y = i*(200+16)
        sheet.paste(c, (0, y+16), c)
        dr.text((4, y+2), f"{tag}_{i:02d}", fill=(255,220,120))
        # 画一条中心竖线参考
        dr.line([(W//2, y+16), (W//2, y+216)], fill=(255,80,80), width=1)
    sheet.save(rf"C:\dev\JinMod\art_src\reference\_feet_{tag}.png")
    print(tag, sheet.size)