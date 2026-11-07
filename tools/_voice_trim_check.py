#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检查 trimmed 目录里的文件是否静音，并和原版对比。"""
import os
import wave

import numpy as np

V = r"C:\dev\JinMod\art_src\reference\jin\voice"
T = os.path.join(V, "trimmed")


def stat(p):
    with wave.open(p, "rb") as w:
        n = w.getnframes()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    return n, (np.abs(pcm).max() if pcm.size else 0), (np.sqrt(np.mean(pcm**2)) if pcm.size else 0)


bad = []
ok = 0
for f in sorted(os.listdir(T)):
    if not f.endswith(".wav"):
        continue
    p = os.path.join(T, f)
    n, peak, rms = stat(p)
    if peak < 100:
        bad.append((f, n, peak, rms))

print(f"trimmed 文件数: {len([f for f in os.listdir(T) if f.endswith('.wav')])}")
print(f"静音（峰值<100）: {len(bad)}")
for f, n, peak, rms in bad[:10]:
    print(f"  {f:16} {n:6} 样本  峰值 {peak:.0f}  RMS {rms:.1f}")

print("\n对比前 5 个正常文件的原始版本:")
shown = 0
for f in sorted(os.listdir(T)):
    if not f.endswith(".wav"):
        continue
    p = os.path.join(T, f)
    n, peak, rms = stat(p)
    if peak >= 100:
        op = os.path.join(V, f)
        if os.path.exists(op):
            n2, peak2, rms2 = stat(op)
            print(f"  {f:16} trimmed {n:6} 样本 峰值 {peak:6.0f} | 原始 {n2:6} 样本 峰值 {peak2:6.0f}")
            shown += 1
            if shown >= 5:
                break
