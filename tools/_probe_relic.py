from PIL import Image
import os
base = r"C:\dev\JinMod\JinMod\images\relics"
for rel in ["relic.png","suzanoo.png","suzanoo_outline.png","big/suzanoo.png","relic_outline.png"]:
    p = os.path.join(base, rel.replace("/", os.sep))
    if os.path.exists(p):
        im = Image.open(p)
        print(f"{rel:24} {im.size} {im.mode}")
# 源图
src = r"C:\dev\JinMod\art_src\reference\jin\gallery\art_chibi_01jn.png"
im = Image.open(src)
print(f"\n源图 chibi: {im.size} {im.mode}")
bbox = im.convert("RGBA").getchannel("A").getbbox()
print("不透明区域:", bbox)