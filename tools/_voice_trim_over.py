#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""找出 trimmed 里被裁过头（时长骤减）或过短的文件。"""
import os
import wave

import numpy as np

V = r"C:\dev\JinMod\art_src\reference\jin\voice"
T = os.path.join(V, "trimmed")


def dur(p):
    with wave.open(p, "rb") as w:
        return w.getnframes() / w.getframerate()


rows = []
for f in sorted(os.listdir(T)):
    if not f.endswith(".wav"):
        continue
    a = os.path.join(V, f)
    b = os.path.join(T, f)
    if not os.path.exists(a):
        continue
    d1, d2 = dur(a), dur(b)
    rows.append((f, d1, d2, d2 / d1 if d1 else 0))

short = [r for r in rows if r[3] < 0.4]
tiny = [r for r in rows if r[2] < 0.15]
print(f"共 {len(rows)} 条")
print(f"裁后不足原长 40% 的: {len(short)}")
print(f"裁后短于 0.15 秒的: {len(tiny)}")

print(f"\n{'文件':16} {'原始':>6} {'裁剪后':>7} {'保留':>6}")
for f, d1, d2, r in sorted(rows, key=lambda x: x[3])[:12]:
    print(f"{f:16} {d1:6.2f} {d2:7.2f} {r*100:5.0f}%")
