import os, sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac
GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
names = [n for n, _ in iter_fpac(unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())) if n.startswith("jn060")]
print(f"jn060 共 {len(names)} 个条目：")
for n in sorted(names):
    print("  ", n)