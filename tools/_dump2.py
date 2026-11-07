import struct, sys, zlib
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap

g = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data"
for path in [g + r"\Char\char_jn_vri.pac", g + r"\common\cmn_ch_p_jn_0.pac"]:
    d = unwrap(open(path,'rb').read())
    print(f"\n=== {path.split(chr(92))[-1]} ===")
    print("解包大小:", len(d), "头:", d[:8])
    if d[:4] == b"FPAC":
        dstart, total, count = struct.unpack_from("<3I", d, 4)
        unk1, strsize, unk3, unk4 = struct.unpack_from("<4I", d, 16)
        print(f"DATA_START=0x{dstart:X} TOTAL={total} COUNT={count} STRING={strsize} 每项={(dstart-0x20)//count}")
        for i in range(0, min(4, count)):
            off = 0x20 + i*((dstart-0x20)//count)
            chunk = d[off:off+48]
            print(f"  [{i}] {chunk.hex(' ')} |{''.join(chr(b) if 32<=b<127 else '.' for b in chunk)}|")