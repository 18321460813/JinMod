#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用 ffmpeg 的 xwma 解复用器直接解码（可控制字节范围），与 vgmstream 结果对比。"""
import os
import re
import struct
import subprocess

import imageio_ffmpeg
import wave

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice\_测试"
os.makedirs(TMP, exist_ok=True)
ffmpeg = imageio_ffmpeg.get_ffmpeg_exe()
DATA_START = 6400
HASH = struct.pack("<I", 0x31958887)


def entries(bank):
    d = open(os.path.join(RAW, bank), "rb").read()
    recs = []
    for m in re.finditer(re.escape(HASH), d):
        base = m.start() - 8
        if base < 0 or base + 24 > len(d):
            continue
        a, b, c, off, ln, e = struct.unpack_from("<6I", d, base)
        if c == 0x31958887:
            recs.append((off, ln))
    recs.sort()
    return d, recs


def xwma(blob, rate=44100, ch=1, avg=8250, align=2048):
    fmt = struct.pack("<HHIIHH", 0x0161, ch, rate, avg, align, 16)
    body = (b"XWMA" + b"fmt " + struct.pack("<I", len(fmt)) + fmt
            + b"data" + struct.pack("<I", len(blob)) + blob)
    return b"RIFF" + struct.pack("<I", len(body)) + body


def duration(path):
    with wave.open(path, "rb") as w:
        return w.getnframes() / w.getframerate()


d0, e0 = entries("vbtl_jn_0.xwb")
d1, e1 = entries("vbtl_jn_1.xwb")

# jn010a 在第一个包里的第 10 条（索引 9），jn254b 在第二个包
cases = [("jn010a", d0, e0, 9), ("jn000b", d0, e0, 1), ("jn202b", d1, e1, None), ("jn254b", d1, e1, None)]

# 用名字索引找位置
import re as _re
names0 = [m.group().decode("latin1") for m in _re.finditer(rb"jn[0-9]{3}[a-z]", open(os.path.join(RAW, "vbtl_jn_0.xsb"), "rb").read())]
names1 = [m.group().decode("latin1") for m in _re.finditer(rb"jn[0-9]{3}[a-z]", open(os.path.join(RAW, "vbtl_jn_1.xsb"), "rb").read())]

print(f"{'文件':10} {'条目字节':>9} {'vgm时长':>8} {'xwma时长(原长度)':>16} {'xwma时长(+4KB)':>15}")
for name in ("jn010a", "jn000b", "jn202b", "jn254b"):
    if name in names0:
        idx = names0.index(name); d, e = d0, e0
    elif name in names1:
        idx = names1.index(name); d, e = d1, e1
    else:
        print(f"{name}: 找不到"); continue
    off, ln = e[idx]
    blob = d[DATA_START + off: DATA_START + off + ln]
    wide = d[DATA_START + off: DATA_START + off + ln + 4096]

    p1 = os.path.join(TMP, f"_x_{name}_a.xwma")
    open(p1, "wb").write(xwma(blob))
    o1 = os.path.join(TMP, f"_x_{name}_a.wav")
    r1 = subprocess.run([ffmpeg, "-y", "-i", p1, o1], capture_output=True)

    p2 = os.path.join(TMP, f"_x_{name}_b.xwma")
    open(p2, "wb").write(xwma(wide))
    o2 = os.path.join(TMP, f"_x_{name}_b.wav")
    r2 = subprocess.run([ffmpeg, "-y", "-i", p2, o2], capture_output=True)

    d1s = duration(o1) if r1.returncode == 0 and os.path.exists(o1) else -1
    d2s = duration(o2) if r2.returncode == 0 and os.path.exists(o2) else -1
    vgm = os.path.join(r"C:\dev\JinMod\art_src\reference\jin\voice", name + ".wav")
    vd = duration(vgm) if os.path.exists(vgm) else -1
    print(f"{name:10} {ln:9} {vd:8.2f} {d1s:16.2f} {d2s:15.2f}")
    if r1.returncode != 0:
        print("   xwma 错误:", r1.stderr.decode("utf8", "ignore").strip().splitlines()[-1][:120])
