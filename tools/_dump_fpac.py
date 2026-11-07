import struct, zlib
p = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char\char_jn_img.pac"
raw = open(p,'rb').read()
cur = raw
for _ in range(3):
    if cur[:4] != b"DFAS": break
    off = next((i for i in range(8,96) if cur[i:i+2] in (b"\x78\x01",b"\x78\x5e",b"\x78\x9c",b"\x78\xda")), -1)
    cur = zlib.decompress(cur[off:])
d = cur
print("前 0x120 字节:")
for i in range(0, 0x120, 16):
    chunk = d[i:i+16]
    print(f"{i:04X}: {chunk.hex(' '):<48} |{''.join(chr(b) if 32<=b<127 else '.' for b in chunk)}|")
print()
print("作为 u32 LE 从 0x20 开始:")
for i in range(0x20, 0x120, 4):
    v = struct.unpack_from("<I", d, i)[0]
    print(f"  {i:04X}: {v:>12}  0x{v:X}")