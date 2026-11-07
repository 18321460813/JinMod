import struct
src = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(src, "rb").read()
print("header u32 (0..200):")
for o in range(0, 200, 4):
    v, = struct.unpack_from("<I", d, o)
    note = ""
    if 50 <= v <= 400: note = "  <== 可能是文件数"
    print(f"  +{o:3d}: {v}{note}")