import struct

src = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(src, "rb").read()

assert d[:4] == b"GDPC"
fmt_ver, major, minor, patch = struct.unpack_from("<4I", d, 4)
print("pck 版本", fmt_ver, major, minor, patch)
flags = struct.unpack_from("<I", d, 0x30)[0]
file_base = struct.unpack_from("<Q", d, 0x20)[0]
print("file_base", file_base, "flags", hex(flags))

pos = 0x70
count = struct.unpack_from("<I", d, pos)[0]; pos += 4
print("文件数", count)
found = []
for _ in range(count):
    plen = struct.unpack_from("<I", d, pos)[0]; pos += 4
    path = d[pos:pos+plen].split(b"\x00")[0].decode("latin1"); pos += plen
    off, size = struct.unpack_from("<QQ", d, pos); pos += 16
    md5 = d[pos:pos+16]; pos += 16
    fl = struct.unpack_from("<I", d, pos)[0]; pos += 4
    if "idle_00" in path:
        found.append((path, off, size))

for path, off, size in found:
    data = d[file_base + off: file_base + off + size]
    print(f"\n{path}\n  offset={file_base+off} size={size} magic={data[:4]}")
    if data[:4] == b"GST2":
        hdr = data[:56]
        print("  头:", hdr.hex(" "))
        for o in range(4, 28, 4):
            print(f"   +{o}: {struct.unpack_from('<I', hdr, o)[0]}")