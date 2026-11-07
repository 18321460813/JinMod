import struct, re, os, glob

pck = r"C:\dev\JinMod\JinMod\pck_tmp_probe"
src = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(src, "rb").read()
print("pck size:", len(d))
print("magic:", d[:4])

# 找 ctex 文件名
names = re.findall(rb"[ -~]{4,120}\.ctex", d)
hits = [n.decode() for n in names if "idle_00" in n.decode()]
print("idle_00 ctex 名:", hits)

# 找 GST2 头
idx = d.find(b"GST2")
print("GST2 出现位置:", idx)
if idx >= 0:
    hdr = d[idx:idx+56]
    print("头 56 字节:", hdr.hex(" "))
    # 常见布局：magic(4) + version(4) + width(4) + height(4) ...
    for off in (4, 8, 12, 16, 20):
        if off + 8 <= len(hdr):
            a, b = struct.unpack_from("<II", hdr, off)
            print(f"  off {off}: {a} x {b}")