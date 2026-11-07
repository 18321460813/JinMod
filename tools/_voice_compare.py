#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""对比「条目字节数」与「解码出的样本数」，找出被截断的语音。"""
import glob
import os
import re
import struct
import wave

import numpy as np

VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
DATA_START = 6400
HASH = struct.pack("<I", 0x31958887)

# 名字顺序
xsb = open(os.path.join(RAW, "vbtl_jn_0.xsb"), "rb").read()
names0 = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", xsb)]
xsb1 = open(os.path.join(RAW, "vbtl_jn_1.xsb"), "rb").read()
names1 = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", xsb1)]
names = names0 + names1

# 每个条目的字节数
sizes = []
for bank in ("vbtl_jn_0.xwb", "vbtl_jn_1.xwb"):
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
    sizes.extend(ln for _, ln in recs)

print(f"条目 {len(sizes)} 个，名字 {len(names)} 个")

rows = []
for i, name in enumerate(names):
    path = os.path.join(VOICE, name + ".wav")
    if not os.path.exists(path) or i >= len(sizes):
        continue
    with wave.open(path, "rb") as w:
        n = w.getnframes()
        rate = w.getframerate()
    dur = n / rate
    byte_len = sizes[i]
    implied = byte_len * 8 / dur / 1000 if dur else 0    # kbps
    rows.append((name, byte_len, n, dur, implied))

rates = np.array([r[4] for r in rows])
print(f"\n隐含码率：中位数 {np.median(rates):.1f} kbps")
print("码率异常高 = 字节多但解出来的音频短 = 被截断")

rows.sort(key=lambda t: -t[4])
print(f"\n{'文件':12} {'字节':>7} {'样本':>7} {'时长':>6} {'隐含码率':>9}")
for name, bl, n, dur, imp in rows[:10]:
    print(f"{name:12} {bl:7} {n:7} {dur:6.2f} {imp:9.1f}")

print("\n参考（用户说完整的）:")
for target in ("jn254b", "jn010a", "jn000b", "jn202b"):
    for name, bl, n, dur, imp in rows:
        if name == target:
            print(f"{name:12} {bl:7} {n:7} {dur:6.2f} {imp:9.1f}")
