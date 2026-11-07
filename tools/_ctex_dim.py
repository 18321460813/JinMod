import struct
src = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(src, "rb").read()

offs = []
i = 0
while True:
    i = d.find(b"GST2", i)
    if i < 0: break
    offs.append(i)
    i += 4

print("GST2 数量:", len(offs))

def webp_dim(data):
    if data[:4] != b"RIFF" or data[8:12] != b"WEBP":
        return None
    chunk = data[12:16]
    if chunk == b"VP8 ":
        w, h = struct.unpack_from("<HH", data, 26)
        return (w & 0x3FFF, h & 0x3FFF)
    if chunk == b"VP8L":
        b = data[21:25]
        bits = b[0] | (b[1] << 8) | (b[2] << 16) | (b[3] << 24)
        w = (bits & 0x3FFF) + 1
        h = ((bits >> 14) & 0x3FFF) + 1
        return (w, h)
    return None

for o in offs[:12]:
    hdr = d[o:o+56]
    payload = d[o+56:o+56+40]
    print(f"  GST2@{o}: hdr_u32={[struct.unpack_from('<I',hdr,k)[0] for k in (4,8,12,16)]} payload={payload[:4]} dim={webp_dim(d[o+56:o+56+2000])}")