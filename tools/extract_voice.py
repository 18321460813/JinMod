#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""导出琴恩战斗语音：125 条波形 + 3 种候选解码，供确认编码。"""
import os
import re
import struct
import subprocess

import imageio_ffmpeg

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
OUT = r"C:\dev\JinMod\art_src\reference\jin\voice"
TEST = os.path.join(OUT, "_测试")
os.makedirs(OUT, exist_ok=True)
os.makedirs(TEST, exist_ok=True)

xwb = open(os.path.join(RAW, "vbtl_jn_0.xwb"), "rb").read()
xsb = open(os.path.join(RAW, "vbtl_jn_0.xsb"), "rb").read()
DATA_START = 6400

# ---- 名字（cue 名）----
names = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", xsb)]

# ---- 波形表（哈希 0x31958887 定位）----
HASH = struct.pack("<I", 0x31958887)
recs = []
for m in re.finditer(re.escape(HASH), xwb):
    base = m.start() - 8
    if base < 0 or base + 24 > len(xwb):
        continue
    a, b, c, off, ln, e = struct.unpack_from("<6I", xwb, base)
    if c == 0x31958887:
        recs.append((base, off, ln))
recs.sort()

print(f"波形 {len(recs)} 条，名字 {len(names)} 个")

# ---- 导出原始块 ----
os.makedirs(os.path.join(OUT, "raw_blocks"), exist_ok=True)
waves = []
for i, (_, off, ln) in enumerate(recs):
    data = xwb[DATA_START + off: DATA_START + off + ln]
    waves.append(data)
    open(os.path.join(OUT, "raw_blocks", f"{i:03d}.bin"), "wb").write(data)
print(f"已导出 {len(waves)} 个原始块到 raw_blocks\\")

# ---- 三种候选解码（只做第一条，供试听）----
ffmpeg = imageio_ffmpeg.get_ffmpeg_exe()


def wav_wrap(data, tag, channels, rate, bits, block_align):
    byte_rate = rate * block_align // 256 if tag != 1 else rate * channels * bits // 8
    fmt = struct.pack("<HHIIHH", tag, channels, rate, byte_rate, block_align, bits)
    body = (b"WAVE" + b"fmt " + struct.pack("<I", len(fmt)) + fmt
            + b"data" + struct.pack("<I", len(data)) + data)
    return b"RIFF" + struct.pack("<I", len(body)) + body


sample = waves[0]
cands = [
    ("A_IMA_ADPCM_44100", dict(tag=0x11, channels=1, rate=44100, bits=4, block_align=512)),
    ("B_MS_ADPCM_44100", dict(tag=2, channels=1, rate=44100, bits=4, block_align=512)),
    ("C_PCM16_44100", dict(tag=1, channels=1, rate=44100, bits=16, block_align=2)),
]

for label, kw in cands:
    src = os.path.join(TEST, f"{label}.wav")
    open(src, "wb").write(wav_wrap(sample, **kw))
    dst = os.path.join(TEST, f"{label}_out.wav")
    r = subprocess.run([ffmpeg, "-y", "-i", src, "-ac", "1", "-ar", "44100", dst],
                       capture_output=True)
    if r.returncode == 0 and os.path.exists(dst):
        dur = os.path.getsize(dst) / (44100 * 2)
        print(f"  {label}: 输出 {dur:.2f} 秒")
    else:
        print(f"  {label}: 解码失败")
