#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""打印指定语音首尾的能量包络，判断是否中途硬切。"""
import os
import wave

import numpy as np

VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"


def envelope(path, win_ms=10):
    with wave.open(path, "rb") as w:
        n = w.getnframes()
        rate = w.getframerate()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    win = int(rate * win_ms / 1000)
    k = pcm.size // win
    rms = np.array([np.sqrt(np.mean(pcm[i*win:(i+1)*win] ** 2)) for i in range(k)])
    peak = rms.max() if rms.size else 1
    return rms / (peak + 1e-9), rate, pcm.size / rate


for name in ("jn010a", "jn254b", "jn202b", "jn000b"):
    p = os.path.join(VOICE, name + ".wav")
    if not os.path.exists(p):
        continue
    env, rate, dur = envelope(p)
    print(f"=== {name}  {dur:.2f}s  {env.size} 个 10ms 窗口 ===")
    print("  开头 12 窗:", " ".join(f"{v:.2f}" for v in env[:12]))
    print("  结尾 12 窗:", " ".join(f"{v:.2f}" for v in env[-12:]))
    active = np.where(env > 0.15)[0]
    if active.size:
        print(f"  有声区间: {active[0]*0.01:.2f}s ~ {active[-1]*0.01:.2f}s  "
              f"（结尾静音 {(env.size-1-active[-1])*0.01:.2f}s）")
    print()
