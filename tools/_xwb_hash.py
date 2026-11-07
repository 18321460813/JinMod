#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用固定哈希字段定位 XWB 波形条目表，导出全部波形。"""
import os
import re
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
xwb = open(os.path.join(OUT, "vbtl_jn_0.xwb"), "rb").read()
DATA_START = 6400
HASH = struct.pack("<I", 0x31958887)

positions = [m.start() for m in re.finditer(re.escape(HASH), xwb)]
print(f"哈希字段出现 {len(positions)} 次")

recs = []
for p in positions:
    base = p - 8
    if base < 0 or base + 24 > len(xwb):
        continue
    a, b, c, off, ln, e = struct.unpack_from("<6I", xwb, base)
    if c != 0x31958887:
        continue
    recs.append((base, off, ln, b))

recs.sort()
print(f"有效记录 {len(recs)} 条")
print("前 5:", [(hex(b), o, l, hex(bb)) for b, o, l, bb in recs[:5]])
print("后 3:", [(hex(b), o, l, hex(bb)) for b, o, l, bb in recs[-3:]])

# 记录是否 24 字节等距
gaps = {recs[i+1][0] - recs[i][0] for i in range(len(recs) - 1)}
print("记录间距:", sorted(gaps)[:5], "..." if len(gaps) > 5 else "")

offs = sorted((o, l) for _, o, l, _ in recs)
cover = offs[-1][0] + offs[-1][1] if offs else 0
print(f"覆盖 {cover} / 数据区 {len(xwb) - DATA_START}")
print("最小偏移:", offs[0], " 最大结束:", cover)

# 检查是否首尾相接
gaps_off = []
for i in range(len(offs) - 1):
    if offs[i][0] + offs[i][1] != offs[i+1][0]:
        gaps_off.append((offs[i][0] + offs[i][1], offs[i+1][0], offs[i+1][0] - (offs[i][0] + offs[i][1])))
print("不连续处:", gaps_off[:5], f"（共 {len(gaps_off)} 处）")
