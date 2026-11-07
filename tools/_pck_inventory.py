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

print("pck 内纹理总数:", len(offs))
for (w, h), c in sorted(dims.items(), key=lambda kv: -kv[1]):
    tag = ""
    if (w, h) == (1333, 768): tag = "  <-- 立绘动作帧（BCBF 解包）"
    if (w, h) == (1000, 760): tag = "  <-- 大卡图"
    if (w, h) == (250, 190):  tag = "  <-- 小卡图"
    print(f"  {w}x{h}  ×{c}{tag}")

print()
# 动作帧名字
names = [n.decode() for n in __import__("re").findall(rb"(?:idle|glove|guard|crouch|hit|victory|overload|attack)_[0-9]+\.png", d)]
print("动作帧文件名数量:", len(set(names)))

# 卡图名字
cards = [n.decode() for n in __import__("re").findall(rb"[a-z_]+\.png", d)]
print("png 名字样本:", sorted(set(cards))[:8])