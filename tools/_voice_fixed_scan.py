#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检查 fixed 里每条语音的实际音量，找出静音的。"""
import os
import wave

import numpy as np

F = r"C:\dev\JinMod\art_src\reference\jin\voice\fixed"

rows = []
for f in sorted(os.listdir(F)):
    if not f.endswith(".wav"):
        continue
    p = os.path.join(F, f)
    with wave.open(p, "rb") as w:
        n = w.getnframes()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    peak = float(np.abs(pcm).max()) if pcm.size else 0
    rms = float(np.sqrt(np.mean(pcm**2))) if pcm.size else 0
    rows.append((f, n, peak, rms))

silent = [r for r in rows if r[3] < 300]
quiet = [r for r in rows if 300 <= r[3] < 2000]
loud = [r for r in rows if r[3] >= 2000]

print(f"总数 {len(rows)}")
print(f"  静音/几乎无声 (RMS<300): {len(silent)}")
print(f"  很轻 (300~2000): {len(quiet)}")
print(f"  正常 (>=2000): {len(loud)}")

print("\n前 10 个静音的:")
for f, n, peak, rms in silent[:10]:
    print(f"  {f:32} {n:6} 样本  峰值 {peak:6.0f}  RMS {rms:7.1f}")

if rows:
    rs = np.array([r[3] for r in rows])
    print(f"\nRMS: 最小 {rs.min():.0f}  中位 {np.median(rs):.0f}  最大 {rs.max():.0f}")
