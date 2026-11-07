#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""细看可疑语音的波形特征：削波比例、频谱平坦度、样本形态。"""
import os
import wave

import numpy as np

VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"


def analyze(name):
    p = os.path.join(VOICE, name + ".wav")
    with wave.open(p, "rb") as w:
        n = w.getnframes()
        rate = w.getframerate()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    peak = np.abs(pcm).max()
    clipped = int(np.sum(np.abs(pcm) >= 32700))
    ratio = clipped / pcm.size * 100

    # 频谱平坦度（噪声≈1，语音≈0.1~0.4）
    spec = np.abs(np.fft.rfft(pcm * np.hanning(pcm.size)))
    spec = spec[spec > 0]
    flat = float(np.exp(np.mean(np.log(spec))) / np.mean(spec))

    # 高频能量占比（>12kHz）
    freqs = np.fft.rfftfreq(pcm.size, 1 / rate)
    mag = np.abs(np.fft.rfft(pcm * np.hanning(pcm.size)))
    hf = float(mag[freqs > 12000].sum() / (mag.sum() + 1e-9) * 100)

    print(f"{name:10} 时长 {pcm.size/rate:5.2f}s  峰值 {peak:6.0f}  削波 {ratio:5.2f}%  "
          f"频谱平坦度 {flat:.3f}  高频占比 {hf:5.2f}%")
    return pcm


print("=== 中部样本（看波形是否平滑）===")
for name in ("jn306a", "jn254b", "jn010a"):
    pcm = analyze(name)
    mid = pcm[pcm.size // 2: pcm.size // 2 + 24]
    print(f"   {name} 中部 24 个样本: {' '.join(f'{int(v):6d}' for v in mid)}")
    print()
