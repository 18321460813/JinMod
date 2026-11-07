#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从游戏截图里量出卡牌画区的实际宽高比。"""
import os

import numpy as np
from PIL import Image

SHOT = r"C:\Users\冯四友\.dsh\attachments\v1\objects\f7\f70a855635a69e0fb9c4e66ee4afb3db106b09f07b1b694f57a80f8a2d5c6b13"

im = Image.open(SHOT).convert("RGB")
print("截图尺寸:", im.size)
a = np.asarray(im).astype(np.int16)

# 找「很黑」的区域：占位图背景是纯黑
dark = (a.sum(axis=2) < 60)

# 只在中部找（排除卡框外）
h, w = dark.shape
ys, xs = np.where(dark)
if xs.size == 0:
    print("没找到黑色区域")
    raise SystemExit(1)

# 取最大连通块的包围盒（粗略：用直方图找主区间）
col_counts = dark.sum(axis=0)
row_counts = dark.sum(axis=1)
cols = np.where(col_counts > h * 0.25)[0]
rows = np.where(row_counts > w * 0.25)[0]
if cols.size and rows.size:
    x0, x1 = cols.min(), cols.max()
    y0, y1 = rows.min(), rows.max()
    bw, bh = x1 - x0 + 1, y1 - y0 + 1
    print(f"画区（黑底）: x {x0}~{x1} ({bw} px), y {y0}~{y1} ({bh} px)")
    print(f"宽高比 = {bw}/{bh} = {bw/bh:.3f}")
    print(f"25:19 = {25/19:.3f}")
    print(f"19:25 = {19/25:.3f}")
    print(f"1:1   = 1.000")
