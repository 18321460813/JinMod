#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检测导出语音是否被截断：首尾是否硬切、时长是否为 1024 样本倍数。"""
import glob
import os
import wave
from collections import Counter

import numpy as np

VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
files = sorted(glob.glob(os.path.join(VOICE, "jn*.wav")))

edge_start_hi = 0
edge_end_hi = 0
mult = Counter()
stats = []

for p in files:
    with wave.open(p, "rb") as w:
        n = w.getnframes()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    if pcm.size < 500:
        continue
    peak = np.abs(pcm).max()
    if peak < 1:
        continue

    head = np.abs(pcm[:64]).max() / peak
    tail = np.abs(pcm[-64:]).max() / peak

    # 前 30ms 与后 30ms 的能量占比
    k = 1323  # 30ms @44.1k
    head_e = np.sqrt(np.mean(pcm[:k] ** 2)) / (np.sqrt(np.mean(pcm ** 2)) + 1e-9)
    tail_e = np.sqrt(np.mean(pcm[-k:] ** 2)) / (np.sqrt(np.mean(pcm ** 2)) + 1e-9)

    if head > 0.5:
        edge_start_hi += 1
    if tail > 0.5:
        edge_end_hi += 1

    for m in (1024, 2048, 4096):
        if n % m == 0:
            mult[m] += 1

    stats.append((os.path.basename(p), n, head, tail, head_e, tail_e))

total = len(stats)
print(f"分析 {total} 条\n")
print(f"开头第一个样本就接近峰值（硬切）: {edge_start_hi} 条 ({edge_start_hi/total*100:.0f}%)")
print(f"结尾最后一个样本接近峰值（硬切）: {edge_end_hi} 条 ({edge_end_hi/total*100:.0f}%)")
print(f"时长是 1024 样本整数倍的: {mult[1024]} 条 ({mult[1024]/total*100:.0f}%)")
print(f"时长是 2048 样本整数倍的: {mult[2048]} 条 ({mult[2048]/total*100:.0f}%)")

print("\n结尾最硬的 8 条:")
stats.sort(key=lambda t: -(t[3]))
print(f"{'文件':12} {'样本数':>7} {'首':>5} {'尾':>5} {'首能量':>7} {'尾能量':>7}")
for name, n, h, t, he, te in stats[:8]:
    print(f"{name:12} {n:7} {h:5.2f} {t:5.2f} {he:7.2f} {te:7.2f}")
