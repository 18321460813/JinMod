#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""沿中线采样，找出纯黑画区的实际上下边界。"""
import numpy as np
from PIL import Image

SHOT = r"C:\Users\冯四友\.dsh\attachments\v1\objects\f7\f70a855635a69e0fb9c4e66ee4afb3db106b09f07b1b694f57a80f8a2d5c6b13"
im = Image.open(SHOT).convert("RGB")
a = np.asarray(im)
h, w, _ = a.shape
cx = w // 2

print("中线（x=%d）从上到下每 10 行的颜色:" % cx)
prev = None
for y in range(0, h, 10):
    r, g, b = a[y, cx]
    tag = ""
    if max(r, g, b) < 20:
        tag = "  ← 纯黑"
    print(f"  y={y:3d}  ({r:3d},{g:3d},{b:3d}){tag}")

# 纯黑区块的连续区间（取最长的一段）
pure = np.array([max(a[y, cx]) < 20 for y in range(h)])
runs = []
start = None
for y, v in enumerate(pure):
    if v and start is None:
        start = y
    elif not v and start is not None:
        runs.append((start, y - 1))
        start = None
if start is not None:
    runs.append((start, h - 1))
runs.sort(key=lambda r: r[1] - r[0], reverse=True)
print("\n纯黑区间（按长度）:", runs[:3])
