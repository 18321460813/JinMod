#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""定位 XWB 条目表，导出波形块，并试解第一个样本。"""
import os
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
d = open(os.path.join(OUT, "vbtl_jn_0.xwb"), "rb").read()

DATA_START = 6400

# 条目记录长 24 字节：offset 在 +12，length 在 +16
def try_entry(pos):
    if pos + 24 > len(d):
        return None
    a, b, c, off, ln, e = struct.unpack_from("<6I", d, pos)
    if not (DATA_START <= off <= len(d)):
        return None
    if not (0 < ln <= len(d) - off):
        return None
    return (a, b, c, off, ln, e)

# 从文件里找表中第一条（offset == DATA_START）
found = []
for pos in range(0, 4096, 4):
    r = try_entry(pos)
    if r and r[3] == DATA_START:
        found.append(pos)
print("offset==6400 的记录位置:", [hex(x) for x in found])

if found:
    base = found[0]
    # 往前对齐：假设从 base 开始表就是完整的
    print(f"\n表起点 {hex(base)}，按 24 字节步长读：")
    offs = []
    pos = base
    while pos + 24 <= len(d) and len(offs) < 400:
        r = try_entry(pos)
        if not r:
            break
        a, b, c, off, ln, e = r
        offs.append((off, ln))
        if len(offs) <= 6:
            print(f"  #{len(offs)-1}: off={off} len={ln}  a={a:#x} b={b:#x} c={c:#x}")
        pos += 24
    print(f"  共 {len(offs)} 条")

    total = sum(l for _, l in offs)
    print(f"  长度合计 {total}，数据区 {len(d)-DATA_START}")
    first = offs[0]
    print(f"\n第一条数据 {first[1]} 字节，头部: {d[first[0]:first[0]+32].hex(' ')}")
