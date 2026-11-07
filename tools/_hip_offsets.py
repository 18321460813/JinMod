import struct, sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac

g = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
entries = list(iter_fpac(unwrap(open(g + r"\char_jn_img.pac", "rb").read())))
for name, blob in entries[:14]:
    if not (name.startswith("jn000") or name.startswith("jn001")):
        continue
    h1 = struct.unpack_from("<7I", blob, 4)      # DATA[0..6]
    h2 = struct.unpack_from("<8I", blob, 32)     # DATA[7..14]
    print(f"{name:16} canvas={h1[3]}x{h1[4]}  img={h2[0]}x{h2[1]}  h2={h2[2:6]}")