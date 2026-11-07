#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""语音完整性检测：爆音/削波/直流偏移/包边界异常。"""
import glob
import os
import wave

import numpy as np

VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
files = sorted(glob.glob(os.path.join(VOICE, "jn*.wav")))

clip_count = 0
dc_max = 0.0
click_total = 0
boundary_clicks = 0
mid_clicks = 0
details = []

PACKET = 2048   # WMA 包长（样本）

for p in files:
    with wave.open(p, "rb") as w:
        n = w.getnframes()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    if pcm.size < PACKET * 2:
        continue

    peak = np.abs(pcm).max()
    if peak >= 32700:
        clip_count += 1

    dc = abs(float(pcm.mean()))
    dc_max = max(dc_max, dc)

    # 相邻样本跳变（爆音）
    diff = np.abs(np.diff(pcm))
    thr = peak * 0.5
    idx = np.where(diff > thr)[0]

    # 区分：是否落在 2048 样本包边界附近（±2 样本）
    b = 0
    m = 0
    for i in idx:
        if i % PACKET <= 2 or PACKET - (i % PACKET) <= 2:
            b += 1
        else:
            m += 1
    boundary_clicks += b
    mid_clicks += m
    click_total += idx.size

    if idx.size > 0:
        details.append((os.path.basename(p), int(idx.size), int(b), int(m)))

total_samples = sum(1 for _ in files)
print(f"检测 {len(files)} 条语音")
print()
print(f"削波（峰值≥32700）: {clip_count} 条")
print(f"最大直流偏移: {dc_max:.1f}（正常应 < 100）")
print(f"爆音（跳变 > 峰值50%）总数: {click_total}")
print(f"  其中位于 2048 样本包边界: {boundary_clicks}")
print(f"  位于中间（真实语音突变）: {mid_clicks}")
print()
print("如果包边界出现大量跳变，说明解码在包拼接处有问题。")
if details:
    print("\n爆音最多的 6 条:")
    for name, n, b, m in sorted(details, key=lambda t: -t[1])[:6]:
        print(f"  {name:12} 跳变 {n:4}（边界 {b}, 中间 {m}）")
