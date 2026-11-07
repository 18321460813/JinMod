#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""校验导出的语音：时长、是否人声，并生成索引表。"""
import glob
import os
import subprocess
import wave

import numpy as np

VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
files = sorted(glob.glob(os.path.join(VOICE, "jn*.wav")))
print(f"共 {len(files)} 个文件\n")


def pitch_strength(path):
    with wave.open(path, "rb") as w:
        n = w.getnframes()
        if n < 8192:
            return 0.0
        w.setpos(max(0, n // 4))
        data = w.readframes(8192)
    pcm = np.frombuffer(data, dtype="<i2").astype(np.float32)
    if pcm.size < 4096:
        return 0.0
    pcm = pcm - pcm.mean()
    if np.abs(pcm).max() < 1e-6:
        return 0.0
    ac = np.correlate(pcm, pcm, mode="full")[len(pcm)-1:]
    ac /= (ac[0] + 1e-9)
    return float(np.max(ac[40:500]))


rows = []
for p in files:
    with wave.open(p, "rb") as w:
        dur = w.getnframes() / w.getframerate()
        rate = w.getframerate()
        ch = w.getnchannels()
        sw = w.getsampwidth()
    rows.append((os.path.basename(p), dur, rate, ch, sw))

durs = [r[1] for r in rows]
print(f"时长合计 {sum(durs):.1f} 秒，单条 {min(durs):.2f} ~ {max(durs):.2f} 秒")
print(f"采样率 {rows[0][2]}，声道 {rows[0][3]}，位深 {rows[0][4]*8} bit")

sample = os.path.join(VOICE, "jn000a.wav")
print(f"\n人声校验（基音强度，>0.3 为人声）: {pitch_strength(sample):.3f}")

# 索引表
idx = os.path.join(VOICE, "语音索引.md")
with open(idx, "w", encoding="utf-8") as fh:
    fh.write("# 如月琴恩 语音清单\n\n")
    fh.write(f"共 {len(rows)} 条，合计 {sum(durs):.1f} 秒。\n\n")
    fh.write("| 文件名 | 时长 | 大小 |\n|---|---|---|\n")
    for name, dur, *_ in rows:
        size = os.path.getsize(os.path.join(VOICE, name)) / 1024
        fh.write(f"| {name} | {dur:.2f}s | {size:.0f} KB |\n")
print(f"\n索引已写入: {idx}")
