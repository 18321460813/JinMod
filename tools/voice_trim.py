#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""去掉语音首尾的静音填充（WMA 包对齐会产生），并加 3ms 淡入淡出防爆音。"""
import glob
import os
import wave

import numpy as np

VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
OUT = os.path.join(VOICE, "trimmed")
os.makedirs(OUT, exist_ok=True)

FADE = 130          # 3ms @44.1k
THRESH = 0.012      # 相对峰值的静音阈值


def trim(pcm):
    peak = np.abs(pcm).max()
    if peak < 1:
        return pcm, 0, 0
    thr = peak * THRESH
    loud = np.where(np.abs(pcm) > thr)[0]
    if loud.size == 0:
        return pcm, 0, 0
    a = max(0, loud[0] - FADE)
    b = min(pcm.size, loud[-1] + 1 + FADE)
    out = pcm[a:b].copy()
    n = min(FADE, out.size // 2)
    if n > 0:
        ramp = np.linspace(0, 1, n, dtype=np.float32)
        out[:n] *= ramp
        out[-n:] *= ramp[::-1]
    return out, a, pcm.size - b


removed_head = 0
removed_tail = 0
count = 0
for p in sorted(glob.glob(os.path.join(VOICE, "jn*.wav"))):
    with wave.open(p, "rb") as w:
        n, rate, ch, sw = w.getnframes(), w.getframerate(), w.getnchannels(), w.getsampwidth()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    out, a, b = trim(pcm)
    removed_head += a
    removed_tail += b
    count += 1
    with wave.open(os.path.join(OUT, os.path.basename(p)), "wb") as w:
        w.setnchannels(ch)
        w.setsampwidth(sw)
        w.setframerate(rate)
        w.writeframes(out.astype("<i2").tobytes())

print(f"处理 {count} 条")
print(f"共裁掉开头静音 {removed_head/44100:.1f} 秒，结尾静音 {removed_tail/44100:.1f} 秒")
print(f"平均每条：开头 {removed_head/count/44100*1000:.0f}ms，结尾 {removed_tail/count/44100*1000:.0f}ms")
print(f"输出目录: {OUT}")
