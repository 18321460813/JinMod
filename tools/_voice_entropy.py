#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""判断语音数据区到底是什么：熵、周期性、块结构。"""
import os
import re
import struct
from collections import Counter

import numpy as np

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
xwb = open(os.path.join(RAW, "vbtl_jn_0.xwb"), "rb").read()
DATA_START = 6400
data = xwb[DATA_START:]

def entropy(b):
    c = Counter(b)
    n = len(b)
    return -sum((v/n) * np.log2(v/n) for v in c.values())

print(f"数据区 {len(data)} 字节，熵 {entropy(data[:200000]):.2f} bit/字节")
print("（压缩音频通常 7.0~8.0；表格/偏移数据通常 4~6）")

# 逐字节周期检测：找 block 边界处重复度最高的周期
arr = np.frombuffer(data[:400000], dtype=np.uint8)
print("\n周期检测（同相位字节相同的比例，越高越说明有块结构）:")
best = []
for period in (36, 64, 128, 256, 512, 1024, 2048, 2230, 4096):
    if len(arr) <= period * 4:
        continue
    a = arr[:-period]
    b = arr[period:]
    same = float(np.mean(np.abs(a.astype(np.int16) - b.astype(np.int16)) < 4))
    best.append((same, period))
for same, period in sorted(best, reverse=True):
    print(f"  周期 {period:5}: 相同率 {same:.3f}")

# 看数据里是否有反复出现的小片段（帧同步）
print("\n最常见 4 字节片段:")
chunks = Counter(bytes(data[i:i+4]) for i in range(0, min(len(data), 200000), 4))
for chunk, cnt in chunks.most_common(6):
    print(f"  {chunk.hex(' ')}  出现 {cnt} 次")
