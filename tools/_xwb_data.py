#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检查 XWB 数据区起始，判断音频编码方式。"""
import os
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
d = open(os.path.join(OUT, "vbtl_jn_0.xwb"), "rb").read()

start = 6400
print(f"数据区起点 {start}，前 96 字节:")
for i in range(start, start + 96, 16):
    print(f"  {i:04X}: {d[i:i+16].hex(' ')}")

print("\n按 u16 解读（找 wFormatTag / 声道 / 采样率）:")
for off in range(start, start + 48, 2):
    v = struct.unpack_from("<H", d, off)[0]
    print(f"  +{off-start:02X}: {v}")

print("\n尝试把数据区当 ADPCM 块看：查找重复的块头模式")
# MS ADPCM 每块头 7 字节；XBOX ADPCM 每块头 4 字节
# 先看是否有周期性的 0x0000 结构
from collections import Counter
c = Counter(d[start:start+2048])
print("前 2KB 字节分布（前 6）:", c.most_common(6))

print("\n文件末尾 64 字节:")
print("  ", d[-64:].hex(" "))
