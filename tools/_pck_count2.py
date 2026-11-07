import struct
from collections import Counter
p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(p, "rb").read()
offs, i = [], 0
while True:
    i = d.find(b"GST2", i)
    if i < 0: break
    offs.append(i); i += 4
dims = Counter()
for o in offs:
    w, = struct.unpack_from("<I", d, o+8)
    h, = struct.unpack_from("<I", d, o+12)
    dims[(w, h)] += 1
print("1333x768 帧数:", dims.get((1333, 768)), "（应为 64 常规 + 9 死亡 = 73）")
print("纹理总数:", len(offs))