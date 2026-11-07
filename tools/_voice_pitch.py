#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用「基音强度」判断解码是否得到人声（语音有明显周期性，噪声没有）。"""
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


def wav(tag, ch, rate, bits, align):
    byte_rate = rate * ch * bits // 8 if tag == 1 else rate * align // 256
    fmt = struct.pack("<HHIIHH", tag, ch, rate, byte_rate, align, bits)
    body = (b"WAVE" + b"fmt " + struct.pack("<I", len(fmt)) + fmt
            + b"data" + struct.pack("<I", len(blob)) + blob)
    return b"RIFF" + struct.pack("<I", len(body)) + body


def pitch_strength(tag, ch, rate, bits, align):
    p = os.path.join(TMP, "_p.wav")
    open(p, "wb").write(wav(tag, ch, rate, bits, align) if tag else b"")
    raw = os.path.join(TMP, "_p.raw")
    r = subprocess.run([ffmpeg, "-y", "-i", p, "-f", "s16le", "-ac", "1", "-ar", "44100", raw],
                       capture_output=True)
    if r.returncode != 0 or not os.path.exists(raw):
        return None
    pcm = np.fromfile(raw, dtype="<i2").astype(np.float32)
    if pcm.size < 8192:
        return None
    mid = pcm[pcm.size // 4: pcm.size // 4 + 8192]
    mid = mid - mid.mean()
    if np.abs(mid).max() < 1e-6:
        return None
    ac = np.correlate(mid, mid, mode="full")[8191:]
    ac /= (ac[0] + 1e-9)
    lo, hi = 40, 500
    peak = float(np.max(ac[lo:hi]))
    return peak, pcm.size / 44100


rows = []
for tag, label, bits in ((0x11, "IMA", 4), (0x69, "XBOX", 4), (2, "MS", 4), (1, "PCM16", 16)):
    for align in ((33, 36, 65, 256, 512, 1024, 2048, 2230, 4096) if tag != 1 else (2,)):
        for rate in (16000, 22050, 24000, 32000, 44100, 48000):
            s = pitch_strength(tag, 1, rate, bits, align)
            if s:
                rows.append((s[0], label, align, rate, s[1]))

rows.sort(reverse=True)
print(f"{'基音强度':>8} {'类型':6} {'块':>5} {'采样率':>6} {'时长':>6}")
for pk, label, align, rate, dur in rows[:12]:
    print(f"{pk:8.3f} {label:6} {align:5} {rate:6} {dur:6.2f}")
print("\n人声的基音强度通常 > 0.3；噪声 < 0.15")

for f in ("_p.wav", "_p.raw"):
    q = os.path.join(TMP, f)
    if os.path.exists(q):
        os.remove(q)
