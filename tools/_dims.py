import struct
from collections import Counter
src = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(src, "rb").read()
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

for (w, h), c in sorted(dims.items(), key=lambda kv: -kv[1]):
    print(f"  {w}x{h}  ×{c}")