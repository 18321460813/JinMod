#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""诊断 FPAC 内层：打印索引区、搜索 DDS/HIP 数据起点。"""
import sys
import struct
import zlib

import io
from PIL import Image


def outer_unpack(path):
    data = open(path, "rb").read()
    if data[:4] != b"DFAS":
        return data
    for i in range(8, 64):
        if data[i:i + 2] in (b"\x78\x01", b"\x78\x5e", b"\x78\x9c", b"\x78\xda"):
            return zlib.decompress(data[i:])
    return data


p = outer_unpack(sys.argv[1])
print(f"内层大小: {len(p)}")

print("\n前 32 个 u32 (LE):")
vals = [struct.unpack_from("<I", p, i)[0] for i in range(0, 128, 4)]
for i, v in enumerate(vals):
    print(f"  [{i:02d}] off={i*4:03d} BE={struct.unpack_from('>I', p, i*4)[0]:>12}  LE={v:>12}")

for magic in (b"DDS ", b"HIP", b"\x89PNG"):
    idx = p.find(magic)
    print(f"\n搜索 {magic!r}: 首次出现在 {idx}")
    if idx >= 0:
        print(f"  该处前 16 字节: {p[max(0,idx-16):idx].hex(' ')}")
        if magic == b"DDS ":
            h = p[idx:idx+128]
            height, width = struct.unpack_from("<II", h, 12)
            fourcc = h[84:88]
            print(f"  DDS 尺寸: {width} x {height}, fourcc={fourcc}")
            try:
                im = Image.open(io.BytesIO(p[idx:]))
                print(f"  PIL 可读: {im.size} {im.mode}")
            except Exception as e:
                print(f"  PIL 读取失败: {e}")
