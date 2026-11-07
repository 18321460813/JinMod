#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""穷举常见 ADPCM/PCM 参数，用能量包络起伏挑出正确解码。"""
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


def wav_wrap(data, tag, ch, rate, bits, align):
    byte_rate = rate * ch * bits // 8 if tag == 1 else rate * align // 256
    fmt = struct.pack("<HHIIHH", tag, ch, rate, byte_rate, align, bits)
    body = (b"WAVE" + b"fmt " + struct.pack("<I", len(fmt)) + fmt
            + b"data" + struct.pack("<I", len(data)) + data)
    return b"RIFF" + struct.pack("<I", len(body)) + body


def score(wav_bytes):
    p = os.path.join(TMP, "_s.wav")
    open(p, "wb").write(wav_bytes)
    raw = os.path.join(TMP, "_s.raw")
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
    zcr = float(np.mean(np.abs(np.diff(np.sign(pcm))) > 0))
    return cv, zcr, pcm.size / 44100


combos = []
for rate in (16000, 22050, 24000, 32000, 44100, 48000):
    for align in (256, 512, 1024, 2048, 2230, 4096):
        combos.append(("IMA", 0x11, 4, rate, align))
        combos.append(("MS", 2, 4, rate, align))
    for align in (36, 64, 128, 256):
        combos.append(("XBOX", 0x69, 4, rate, align))
    combos.append(("PCM16", 1, 16, rate, 2))

best = []
for label, tag, bits, rate, align in combos:
    s = score(wav_wrap(blob, tag, 1, rate, bits, align))
    if s:
        best.append((s[0], label, tag, rate, align, s[1], s[2]))

best.sort(key=lambda t: -t[0])
print(f"\n{'CV':>6} {'类型':6} {'tag':>4} {'采样率':>7} {'块对齐':>7} {'过零率':>7} {'时长':>6}")
for cv, label, tag, rate, align, zcr, dur in best[:10]:
    print(f"{cv:6.2f} {label:6} {tag:>4} {rate:>7} {align:>7} {zcr:7.3f} {dur:6.2f}")

for f in ("_s.wav", "_s.raw"):
    p = os.path.join(TMP, f)
    if os.path.exists(p):
        os.remove(p)
