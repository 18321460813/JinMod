#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""客观判断哪种解码像人声：能量包络起伏 + 过零率。"""
import glob
import os
import subprocess

import imageio_ffmpeg
import numpy as np

TEST = r"C:\dev\JinMod\art_src\reference\jin\voice\_测试"
ffmpeg = imageio_ffmpeg.get_ffmpeg_exe()

print(f"{'候选':26} {'RMS变异系数':>12} {'过零率':>8} {'最长静音占比':>12}")
print("-" * 64)

for wav in sorted(glob.glob(os.path.join(TEST, "*.wav"))):
    name = os.path.basename(wav)
    if name.endswith("_out.wav") or name.startswith(("A_", "B_", "C_")):
        continue
    raw = os.path.join(TEST, "_tmp.raw")
    r = subprocess.run([ffmpeg, "-y", "-i", wav, "-f", "s16le", "-ac", "1", "-ar", "44100", raw],
                       capture_output=True)
    if r.returncode != 0:
        print(f"{name:26} 解码失败")
        continue
    pcm = np.fromfile(raw, dtype="<i2").astype(np.float32) / 32768.0
    if pcm.size < 1000:
        print(f"{name:26} 太短 ({pcm.size} 样本)")
        continue

    # 分 24 段算 RMS
    seg = max(1, pcm.size // 24)
    rms = np.array([np.sqrt(np.mean(pcm[i*seg:(i+1)*seg] ** 2)) for i in range(24)])
    cv = float(rms.std() / (rms.mean() + 1e-9))

    zcr = float(np.mean(np.abs(np.diff(np.sign(pcm))) > 0))
    quiet = float(np.mean(rms < rms.max() * 0.05))

    print(f"{name:26} {cv:12.2f} {zcr:8.3f} {quiet:12.2f}")

os.remove(os.path.join(TEST, "_tmp.raw")) if os.path.exists(os.path.join(TEST, "_tmp.raw")) else None
print("\n判断依据：")
print("  RMS变异系数 越大越像「有起伏的语音」（噪声接近 0.3~0.5，语音常 >1.0）")
print("  过零率 语音约 0.02~0.15；接近 0.5 是噪声")
print("  静音占比 正常语音首尾应该有静音段（>0.1）")
