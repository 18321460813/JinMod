#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""全量扫描 trimmed：统计有多少条几乎无声。"""
import os
import wave

import numpy as np

T = r"C:\dev\JinMod\art_src\reference\jin\voice\trimmed"

silent = []
stats = []
for f in sorted(os.listdir(T)):
    if not f.endswith(".wav"):
        continue
    p = os.path.join(T, f)
    with wave.open(p, "rb") as w:
        n = w.getnframes()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    rms = float(np.sqrt(np.mean(pcm**2))) if pcm.size else 0.0
    peak = float(np.abs(pcm).max()) if pcm.size else 0.0
    stats.append((f, n, rms, peak))
    if rms < 300:
        silent.append((f, n, rms, peak))

print(f"文件总数 {len(stats)}")
print(f"RMS < 300（近乎无声）: {len(silent)}")
for f, n, rms, peak in silent[:15]:
    print(f"  {f:16} {n:7} 样本  RMS {rms:7.1f}  峰值 {peak:6.0f}")

rs = np.array([s[2] for s in stats])
print(f"\nRMS 分布：最小 {rs.min():.0f}，中位 {np.median(rs):.0f}，最大 {rs.max():.0f}")
