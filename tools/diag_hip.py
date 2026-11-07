#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""诊断 HIP 结构：解开外层 DFAS/FPAC，定位 HIP，打印头部字段与尾部。"""
import sys
import struct
import zlib


def unwrap(path):
    data = open(path, "rb").read()
    layers = [data]
    cur = data
    for _ in range(3):
        if cur[:4] == b"DFAS":
            off = -1
            for i in range(8, 64):
                if cur[i:i + 2] in (b"\x78\x01", b"\x78\x5e", b"\x78\x9c", b"\x78\xda"):
                    off = i
                    break
            if off < 0:
                break
            cur = zlib.decompress(cur[off:])
            layers.append(cur)
        else:
            break
    return layers


path = sys.argv[1]
layers = unwrap(path)
print(f"文件: {path}")
for i, l in enumerate(layers):
    print(f"  第 {i} 层: {len(l)} 字节, 头 16: {l[:16].hex(' ')}")

final = layers[-1]
hip_off = final.find(b"HIP")
print(f"\nHIP 出现偏移: {hip_off}")
if hip_off < 0:
    # 可能整个文件就是 HIP
    hip_off = 0 if final[:3] == b"HIP" else -1

if hip_off >= 0:
    hip = final[hip_off:]
    print(f"HIP 数据长度: {len(hip)}")
    print(f"\n头部 64 字节:")
    for i in range(0, 64, 16):
        chunk = hip[i:i + 16]
        print(f"  {i:03d}: {chunk.hex(' ')}  |{''.join(chr(b) if 32 <= b < 127 else '.' for b in chunk)}|")
    print("\n头部 u32 解析:")
    for i in range(0, 48, 4):
        be = struct.unpack_from(">I", hip, i)[0]
        le = struct.unpack_from("<I", hip, i)[0]
        print(f"  +{i:02d}: BE={be:>12}  LE={le:>12}  (BE作为宽高: {be if be < 8192 else '-'})")
    print(f"\n尾部 32 字节: {hip[-32:].hex(' ')}")
    # 找可能的调色板/尺寸
    for w, h in ((1920, 1080), (1024, 1024), (512, 512), (1024, 576), (1280, 720)):
        for fmt in (">II", "<II"):
            for i in range(0, 64, 4):
                try:
                    a, b = struct.unpack_from(fmt, hip, i)
                except Exception:
                    continue
                if (a, b) == (w, h) or (a, b) == (h, w):
                    print(f"  ★ 偏移 {i} 命中 {w}x{h} (格式 {fmt})")
