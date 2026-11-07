#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""校验 trimmed 文件的 WAV 头与独立解码器读取结果。"""
import os
import struct
import subprocess

import imageio_ffmpeg

ff = imageio_ffmpeg.get_ffmpeg_exe()
T = r"C:\dev\JinMod\art_src\reference\jin\voice\trimmed"

for f in ("jn015a.wav", "jn008a.wav", "jn000a.wav"):
    p = os.path.join(T, f)
    with open(p, "rb") as fh:
        head = fh.read(44)
    riff, size = struct.unpack("<4sI", head[:8])
    fmt = struct.unpack("<HHIIHH", head[20:36])
    data_size = struct.unpack("<I", head[40:44])[0]
    real = os.path.getsize(p) - 8
    print(f"{f}: RIFF={riff!r} 头声明={size} 实际={real}  "
          f"fmt={fmt[0]} ch={fmt[1]} rate={fmt[2]} bits={fmt[5]} data={data_size}")
    r = subprocess.run([ff, "-hide_banner", "-i", p, "-f", "null", "-"], capture_output=True)
    err = r.stderr.decode("utf8", "ignore")
    dur = [l.strip() for l in err.splitlines() if "Duration" in l]
    print("   ffmpeg:", dur[0] if dur else "无法解码")
