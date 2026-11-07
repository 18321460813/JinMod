#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成多种候选解码，供人耳确认语音编码方式。"""
import os
import re
import struct
import subprocess

import imageio_ffmpeg

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
OUT = r"C:\dev\JinMod\art_src\reference\jin\voice"
TEST = os.path.join(OUT, "_测试")
os.makedirs(TEST, exist_ok=True)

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

# 取一条较长的（便于判断），比如第 2 条 6690 或最长的一条
recs_sorted = sorted(recs, key=lambda t: -t[1])
target = recs_sorted[0]
print(f"用于测试的波形：{target[1]} 字节")

blob = xwb[DATA_START + target[0]: DATA_START + target[0] + target[1]]
ffmpeg = imageio_ffmpeg.get_ffmpeg_exe()


def wav_wrap(data, tag, ch, rate, bits, align):
    if tag == 1:
        byte_rate = rate * ch * bits // 8
    else:
        byte_rate = rate * align // 256
    fmt = struct.pack("<HHIIHH", tag, ch, rate, byte_rate, align, bits)
    body = (b"WAVE" + b"fmt " + struct.pack("<I", len(fmt)) + fmt
            + b"data" + struct.pack("<I", len(data)) + data)
    return b"RIFF" + struct.pack("<I", len(body)) + body


cands = [
    ("1_PCM16_22050", dict(tag=1, ch=1, rate=22050, bits=16, align=2)),
    ("2_PCM16_44100", dict(tag=1, ch=1, rate=44100, bits=16, align=2)),
    ("3_IMA_44100_512", dict(tag=0x11, ch=1, rate=44100, bits=4, align=512)),
    ("4_IMA_22050_512", dict(tag=0x11, ch=1, rate=22050, bits=4, align=512)),
    ("5_MS_22050_512", dict(tag=2, ch=1, rate=22050, bits=4, align=512)),
    ("6_XBOX_44100_36", dict(tag=0x69, ch=1, rate=44100, bits=4, align=36)),
]

for label, kw in cands:
    src = os.path.join(TEST, f"{label}.wav")
    open(src, "wb").write(wav_wrap(blob, **kw))
    print(f"  生成 {label}.wav  ({len(blob)} 字节数据)")

print(f"\n输出目录: {TEST}")
print("请逐个试听，告诉我哪一条听起来是正常的日语人声。")
