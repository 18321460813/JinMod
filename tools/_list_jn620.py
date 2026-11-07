import os, sys, struct
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png
GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
inner = unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())
pals = iter_hpl(os.path.join(GAME, "char_jn_pal.pac"))
ext = pals["jn00_00.hpl"]
found = [(n, b) for n, b in iter_fpac(inner) if n.startswith("jn620")]
print(f"jn620 共 {len(found)} 个条目：")
for n, b in sorted(found):
    img = hip_to_png(b, ext)
    h2 = struct.unpack_from("<8I", b, 32)
    print(f"  {n:22} 图 {img.size}  xoff={h2[2]} yoff={h2[3]}")