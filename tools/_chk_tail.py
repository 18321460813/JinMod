import struct, sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac

p = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char\char_jn_img.pac"
entries = list(iter_fpac(unwrap(open(p,'rb').read())))
print("条目总数:", len(entries))
print("\n最后 8 条:")
for name, blob in entries[-8:]:
    mode = struct.unpack_from("<I", blob, 12)[0] if len(blob) >= 16 else -1
    print(f"  {name:24} {len(blob):>8}B  mode={mode}")

print("\n含 pt / jnef 的条目:")
for i,(name, blob) in enumerate(entries):
    if name.lower().startswith(("pt","jnef")):
        mode = struct.unpack_from("<I", blob, 12)[0] if len(blob) >= 16 else -1
        print(f"  [{i}] {name:24} {len(blob):>8}B mode={mode}")