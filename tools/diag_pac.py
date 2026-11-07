#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""诊断 BBCF .pac 结构：打印头部字段 + zlib 解压结果。"""
import sys
import struct
import zlib

path = sys.argv[1]
data = open(path, "rb").read()
print(f"文件: {path}")
print(f"大小: {len(data)} 字节")
print(f"头部 32 字节 hex: {data[:32].hex(' ')}")
print(f"头部 32 字节 ascii: {''.join(chr(b) if 32 <= b < 127 else '.' for b in data[:32])}")

for i in range(0, 24, 4):
    chunk = data[i:i + 4]
    print(f"  偏移 {i:02d}: BE={struct.unpack('>I', chunk)[0]:>12}  LE={struct.unpack('<I', chunk)[0]:>12}")

ZLIB = (b"\x78\x01", b"\x78\x5e", b"\x78\x9c", b"\x78\xda")
off = -1
for i in range(min(256, len(data) - 1)):
    if data[i:i + 2] in ZLIB:
        off = i
        break
print(f"\n探测到 zlib 起点偏移: {off}")

if off >= 0:
    try:
        out = zlib.decompress(data[off:])
        print(f"zlib.decompress 成功: {len(out)} 字节")
        print(f"解压后头部 hex: {out[:32].hex(' ')}")
        print(f"解压后头部 ascii: {''.join(chr(b) if 32 <= b < 127 else '.' for b in out[:32])}")
    except Exception as e:
        print(f"zlib.decompress 失败: {e}")
        d = zlib.decompressobj()
        try:
            out = d.decompress(data[off:])
            print(f"decompressobj 部分成功: {len(out)} 字节, eof={d.eof}")
            print(f"头部 hex: {out[:32].hex(' ')}")
        except Exception as e2:
            print(f"decompressobj 也失败: {e2}")
