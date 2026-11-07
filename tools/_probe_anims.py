import glob, os
from PIL import Image
# 先看看这几个动作各有多少帧、尺寸如何
SRC = r"C:\dev\JinMod\art_src\reference\jin\actions"
for prefix in ("jn040","jn043","jn050","jn052","jn054","jn038","jn039","jn041","jn044"):
    files = sorted(glob.glob(os.path.join(SRC, prefix + "_*.png")))
    if not files: continue
    sizes = []
    for p in files:
        im = Image.open(p)
        sizes.append(im.size)
    print(f"{prefix}: {len(files)} 帧  尺寸样例 {sizes[:3]}")