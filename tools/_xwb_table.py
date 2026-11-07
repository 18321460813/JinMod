#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""进一步分析 XWB：找条目表、名字表、数据区。"""
import os
import re
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
p = os.path.join(OUT, "vbtl_jn_0.xwb")
d = open(p, "rb").read()

print("文件大小:", len(d))
print("\n头部 u32（0x00 - 0x40）:")
for i in range(0, 0x40, 4):
    v = struct.unpack_from("<I", d, i)[0]
    note = ""
    if 0 < v <= len(d):
        note = "  (可能是指向文件内的偏移)"
    print(f"  +{i:02X}: {v:>10}  0x{v:X}{note}")

# 找 ASCII 名字
names = re.findall(rb"[ -~]{4,32}", d)
interesting = [n.decode("latin1") for n in names if n.lower().startswith(("jn", "vbtl"))]
print("\n含 jn/vbtl 的字符串:", interesting[:10])

# 看 0xBB8 (3000) 附近
for off in (3000, 3148, 3252, 6400):
    print(f"\n偏移 {off} (0x{off:X}) 起 64 字节:")
    print("  ", d[off:off+64].hex(" "))

# 找 8 字节一组的 (offset, size) 增长序列
print("\n扫描表格区：查找 u32 递增对")
pos = 0x100
found = []
while pos < 4096 and len(found) < 6:
    a, b = struct.unpack_from("<II", d, pos)
    if 0 < a <= len(d) and 0 < b <= len(d) - 6400:
        # 检查接下来几对是否也像 (偏移, 长度)
        ok = 0
        for k in range(1, 8):
            a2, b2 = struct.unpack_from("<II", d, pos + k * 8)
            if 0 <= a2 <= len(d) and 0 < b2 <= len(d):
                ok += 1
        if ok >= 7:
            found.append(pos)
    pos += 8
print("  可能的条目表起点:", [hex(x) for x in found])
for f in found[:2]:
    print(f"  在 {hex(f)} 的前 8 项:")
    for k in range(8):
        a, b = struct.unpack_from("<II", d, f + k * 8)
        print(f"    {k}: offset={a} size={b}")
