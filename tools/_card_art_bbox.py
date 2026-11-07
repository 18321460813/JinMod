#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""量出卡牌画区（黑色矩形）的精确包围盒。"""
import numpy as np
from PIL import Image

SHOT = r"C:\Users\冯四友\.dsh\attachments\v1\objects\f7\f70a855635a69e0fb9c4e66ee4afb3db106b09f07b1b694f57a80f8a2d5c6b13"
a = np.asarray(Image.open(SHOT).convert("RGB")).astype(np.int16)
h, w, _ = a.shape

dark = a.max(axis=2) < 25          # 近似纯黑
# 逐行打印黑区宽度，找画区范围
print("行  黑区 x 范围     宽度")
for y in range(90, 470, 10):
    xs = np.where(dark[y])[0]
    if xs.size == 0:
        continue
    # 取最长连续段
    runs, s = [], xs[0]
    for i in range(1, xs.size):
        if xs[i] != xs[i-1] + 1:
            runs.append((s, xs[i-1])); s = xs[i]
    runs.append((s, xs[-1]))
    runs.sort(key=lambda r: r[1]-r[0], reverse=True)
    x0, x1 = runs[0]
    print(f"{y:4d} {x0:4d}~{x1:4d}  {x1-x0+1:4d}")
