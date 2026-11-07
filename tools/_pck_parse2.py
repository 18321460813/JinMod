import struct

src = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(src, "rb").read()

pack_flags = struct.unpack_from("<I", d, 16)[0]
file_base, = struct.unpack_from("<Q", d, 20)
pos = 0x5C
count, = struct.unpack_from("<I", d, pos); pos += 4
print("flags", hex(pack_flags), "file_base", file_base, "count", count)

found = []
for _ in range(count):
    plen, = struct.unpack_from("<I", d, pos); pos += 4
    path = d[pos:pos+plen].split(b"\x00")[0].decode("latin1"); pos += plen
    off, size = struct.unpack_from("<QQ", d, pos); pos += 16
    pos += 16          # md5
    flags_f, = struct.unpack_from("<I", d, pos); pos += 4
    if "idle_00" in path or "charui/anim" in path:
        found.append((path, off, size))

print("命中", len(found))
for path, off, size in found[:4]:
    data = d[file_base + off: file_base + off + size]
    print(f"\n{path}\n  size={size} magic={data[:4]}")
    if data[:4] == b"GST2":
        hdr = data[:56]
        vals = [struct.unpack_from("<I", hdr, o)[0] for o in range(4, 32, 4)]
        print("  header values:", vals)