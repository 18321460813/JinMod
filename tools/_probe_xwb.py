#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""导出琴恩语音的 xsb/xwb 并探测 XWB 波形库结构。"""
import os
import struct
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

DATA = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Sound\Voice"
OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
os.makedirs(OUT, exist_ok=True)

for fn in ("vbtl_jn_0.pac", "vbtl_jn_1.pac"):
    inner = unwrap(open(os.path.join(DATA, fn), "rb").read())
    for name, blob in iter_fpac(inner):
        dst = os.path.join(OUT, name)
        open(dst, "wb").write(blob)
        print("导出:", name, len(blob), "字节")

# 分析 xwb
p = os.path.join(OUT, "vbtl_jn_0.xwb")
d = open(p, "rb").read()
print("\n=== XWB 头 ===")
print("magic:", d[:4])
for i in range(0, 64, 4):
    print(f"  +{i:02d}: {struct.unpack_from('<I', d, i)[0]}")
print("\n前 160 字节 hex:")
for i in range(0, 160, 16):
    chunk = d[i:i+16]
    print(f"  {i:04X}: {chunk.hex(' ')}")
