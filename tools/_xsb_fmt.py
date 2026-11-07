#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在 XSB 中定位 WAVEFORMATEX（编码/声道/采样率/块对齐）。"""
import os
import re
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
d = open(os.path.join(OUT, "vbtl_jn_0.xsb"), "rb").read()

print("=== 采样率扫描 ===")
for rate in (8000, 11025, 16000, 22050, 32000, 44100, 48000):
    pat = struct.pack("<I", rate)
    idxs = [m.start() for m in re.finditer(re.escape(pat), d)]
    if idxs:
        print(f"  {rate}: {len(idxs)} 处，位置 {[hex(i) for i in idxs[:4]]}")

print("\n=== 编码 tag 扫描（u16） ===")
for tag, label in ((1, "PCM"), (2, "MS ADPCM"), (0x161, "WMAv2"), (0x69, "Xbox ADPCM")):
    pat = struct.pack("<H", tag)
    idxs = [m.start() for m in re.finditer(re.escape(pat), d)]
    print(f"  {label:12}: {len(idxs)} 处 {[hex(i) for i in idxs[:4]]}")

# 名字表
names = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", d)]
print(f"\n=== 语音名字 {len(names)} 个 ===")
print("  前 10:", names[:10], "... 后 5:", names[-5:])

# 名字表起点附近的结构
first = d.find(b"jn000a")
print(f"\n名字表起于 {hex(first)}，前面 48 字节:")
print("  ", d[first-48:first].hex(" "))
