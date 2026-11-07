# 对比两种 xoff 解释下的稳定性
import json, os, struct, sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from PIL import Image
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
pals = iter_hpl(os.path.join(GAME, "char_jn_pal.pac"))
ext = pals["jn00_00.hpl"]

frames = []
for name, blob in iter_fpac(unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())):
    if not name.startswith("jn333_"):
        continue
    h1 = struct.unpack_from("<7I", blob, 4)
    h2 = struct.unpack_from("<8I", blob, 32)
    frames.append((name, hip_to_png(blob, ext), h1[3], h2[2], h2[3]))
frames.sort()
frames = frames[:11]

print("帧  图宽 xoff yoff 画布")
for name, img, cw, xo, yo in frames:
    print(f"  {name}  w={img.width:3d} xoff={xo:4d} yoff={yo:3d} canvas={cw}")