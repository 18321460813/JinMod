#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检查 trimmed 里最小的文件是否真的没声音。"""
import os
import wave

import numpy as np

V = r"C:\dev\JinMod\art_src\reference\jin\voice"
T = os.path.join(V, "trimmed")


def stat(p):
    with wave.open(p, "rb") as w:
        n, rate, ch, sw = w.getnframes(), w.getframerate(), w.getnchannels(), w.getsampwidth()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    peak = float(np.abs(pcm).max()) if pcm.size else 0
    rms = float(np.sqrt(np.mean(pcm**2))) if pcm.size else 0
    # 有声帧占比（10ms 帧，RMS > 峰值 RMS 的 5%）
    win = max(1, int(rate * 0.01))
    k = pcm.size // win
    if k == 0:
        return n, rate, ch, sw, peak, rms, 0.0
    fr = np.array([np.sqrt(np.mean(pcm[i*win:(i+1)*win]**2)) for i in range(k)])
    voiced = float(np.mean(fr > fr.max() * 0.05))
    return n, rate, ch, sw, peak, rms, voiced


files = sorted(os.listdir(T))
sizes = [(f, os.path.getsize(os.path.join(T, f))) for f in files if f.endswith(".wav")]
sizes.sort(key=lambda t: t[1])

print("最小的 10 个 trimmed 文件:")
print(f"{'文件':16} {'字节':>7} {'样本':>7} {'采样率':>6} {'声道':>4} {'峰值':>6} {'RMS':>7} {'有声占比':>8}")
for f, sz in sizes[:10]:
    n, rate, ch, sw, peak, rms, v = stat(os.path.join(T, f))
    print(f"{f:16} {sz:7} {n:7} {rate:6} {ch:4} {peak:6.0f} {rms:7.1f} {v*100:7.0f}%")
