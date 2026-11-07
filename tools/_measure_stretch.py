#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""比较「原图里的笑脸」与「游戏里显示的笑脸」的宽高比，量化拉伸。"""
import numpy as np
from PIL import Image

PNG = r"C:\dev\JinMod\JinMod\images\card_portraits\damage_correction.png"
SHOT = r"C:\Users\冯四友\.dsh\attachments\v1\objects\f7\f70a855635a69e0fb9c4e66ee4afb3db106b09f07b1b694f57a80f8a2d5c6b13"

im = Image.open(PNG).convert("RGBA")
a = np.asarray(im)
white = (a[:, :, 0] > 200) & (a[:, :, 1] > 200) & (a[:, :, 2] > 200) & (a[:, :, 3] > 128)
ys, xs = np.where(white)
pw, ph = xs.max() - xs.min() + 1, ys.max() - ys.min() + 1
print(f"原图 {im.size}  白色图形 bbox {pw}x{ph}  宽高比 {pw/ph:.3f}")

s = np.asarray(Image.open(SHOT).convert("RGB")).astype(np.int16)
white2 = (s[:, :, 0] > 210) & (s[:, :, 1] > 210) & (s[:, :, 2] > 210)
# 只看卡牌画区（避开卡框外的白色 UI）：限制在中部
mask = np.zeros_like(white2)
mask[110:290, 60:340] = True
white2 = white2 & mask
ys2, xs2 = np.where(white2)
sw, sh = xs2.max() - xs2.min() + 1, ys2.max() - ys2.min() + 1
print(f"截图里的白色图形 bbox {sw}x{sh}  宽高比 {sw/sh:.3f}")

print()
print(f"宽高比变化: {(sw/sh)/(pw/ph):.3f}  （1.0 = 没拉伸）")
print(f"若 <1 说明被竖向拉伸；若 >1 说明被横向拉伸")
