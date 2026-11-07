from PIL import Image, ImageDraw
import os, re
from collections import defaultdict
d = r"C:\dev\JinMod\art_src\reference\jin\effects"
groups = defaultdict(list)
for fn in sorted(os.listdir(d)):
    if not fn.endswith(".png"): continue
    m = re.match(r"(.+)_([0-9]+)\.png$", fn)
    key = m.group(1) if m else os.path.splitext(fn)[0]
    groups[key].append(fn)
keys = sorted(groups)
print("组数:", len(keys))
cell, cols = 150, 6
rows = (len(keys)+cols-1)//cols
sheet = Image.new("RGB", (cols*cell+20, rows*(cell+18)+20), (22,24,30))
dr = ImageDraw.Draw(sheet)
for i,k in enumerate(keys):
    fn = groups[k][len(groups[k])//2]
    im = Image.open(os.path.join(d, fn)).convert("RGBA")
    im.thumbnail((cell-10, cell-10), Image.LANCZOS)
    x = 10 + (i%cols)*cell
    y = 10 + (i//cols)*(cell+18)
    sheet.paste(im, (x, y), im)
    dr.text((x, y+cell-12), k[:22], fill=(200,200,200))
sheet.save(r"C:\dev\JinMod\art_src\reference\_effects_overview.png")
print("总览:", sheet.size)