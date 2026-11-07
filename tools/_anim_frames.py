from PIL import Image
import os, glob
src = r"C:\dev\JinMod\art_src\reference\jin\actions"
out = r"C:\dev\JinMod\JinMod\images\charui\anim"
os.makedirs(out, exist_ok=True)
for prefix, tag in (("jn000", "idle"), ("jn001", "glove")):
    files = sorted(glob.glob(os.path.join(src, prefix + "_*.png")))
    print(f"{tag}: {len(files)} 帧")
    for i, p in enumerate(files):
        im = Image.open(p).convert("RGBA")
        # 统一裁到内容并缩放到目标高度
        bbox = im.getchannel("A").getbbox()
        if bbox: im = im.crop(bbox)
        h = 420
        scale = h / im.height
        im = im.resize((max(1,int(im.width*scale)), h), Image.LANCZOS)
        im.save(os.path.join(out, f"{tag}_{i:02d}.png"))
print("done")