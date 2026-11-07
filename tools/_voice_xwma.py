#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""尝试把语音数据当 xWMA 封装解码（XACT PC 常用 WMA）。"""
import os
import re
import struct
import subprocess

import imageio_ffmpeg
import numpy as np

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice\_测试"
os.makedirs(TMP, exist_ok=True)
ffmpeg = imageio_ffmpeg.get_ffmpeg_exe()

xwb = open(os.path.join(RAW, "vbtl_jn_0.xwb"), "rb").read()
DATA_START = 6400
HASH = struct.pack("<I", 0x31958887)

recs = []
for m in re.finditer(re.escape(HASH), xwb):
    base = m.start() - 8
    if base < 0 or base + 24 > len(xwb):
        continue
    a, b, c, off, ln, e = struct.unpack_from("<6I", xwb, base)
    if c == 0x31958887:
        recs.append((off, ln))
recs.sort()
off, ln = max(recs, key=lambda t: t[1])
blob = xwb[DATA_START + off: DATA_START + off + ln]
print(f"测试波形 {ln} 字节")


def xwma(blob, rate, ch, avg_bps, block_align, bits=16):
    fmt = struct.pack("<HHIIHH", 0x0161, ch, rate, avg_bps, block_align, bits)
    data = b"fmt " + struct.pack("<I", len(fmt)) + fmt + b"data" + struct.pack("<I", len(blob)) + blob
    body = b"XWMA" + data
    return b"RIFF" + struct.pack("<I", len(body)) + body


def trial(label, bytes_):
    p = os.path.join(TMP, f"xwma_{label}.xwma")
    open(p, "wb").write(bytes_)
    raw = os.path.join(TMP, "_x.raw")
    r = subprocess.run([ffmpeg, "-y", "-i", p, "-f", "s16le", "-ac", "1", "-ar", "44100", raw],
                       capture_output=True)
    if r.returncode != 0 or not os.path.exists(raw):
        return None
    pcm = np.fromfile(raw, dtype="<i2").astype(np.float32) / 32768.0
    if pcm.size < 2000:
        return None
    seg = max(1, pcm.size // 24)
    rms = np.array([np.sqrt(np.mean(pcm[i*seg:(i+1)*seg] ** 2)) for i in range(24)])
    cv = float(rms.std() / (rms.mean() + 1e-9))
    return cv, pcm.size / 44100


print(f"{'配置':24} {'CV':>6} {'时长':>6}")
best = None
for rate in (8000, 11025, 16000, 22050, 32000, 44100, 48000):
    for ch in (1, 2):
        for align in (1024, 2048, 4096, 2230):
            avg = rate * ch * 2
            label = f"{rate}_{ch}ch_{align}"
            s = trial(label, xwma(blob, rate, ch, avg, align))
            if s:
                print(f"{label:24} {s[0]:6.2f} {s[1]:6.2f}")
                if best is None or s[0] > best[0]:
                    best = (s[0], label)

print("\n最佳:", best if best else "全部失败")
