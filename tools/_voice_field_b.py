#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""核对条目里的「样本数」字段与解码结果是否一致。"""
import os
import re
import struct
import wave

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
DATA_START = 6400
HASH = struct.pack("<I", 0x31958887)


def load(bank, xsb):
    d = open(os.path.join(RAW, bank), "rb").read()
    names = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", open(os.path.join(RAW, xsb), "rb").read())]
    recs = []
    for m in re.finditer(re.escape(HASH), d):
        base = m.start() - 8
        if base < 0 or base + 24 > len(d):
            continue
        a, b, c, off, ln, e = struct.unpack_from("<6I", d, base)
        if c == 0x31958887:
            recs.append((off, ln, b))
    recs.sort()
    return names, recs


pairs = []
for bank, xsb in (("vbtl_jn_0.xwb", "vbtl_jn_0.xsb"), ("vbtl_jn_1.xwb", "vbtl_jn_1.xsb")):
    names, recs = load(bank, xsb)
    for name, (off, ln, b) in zip(names, recs):
        p = os.path.join(VOICE, name + ".wav")
        if not os.path.exists(p):
            continue
        with wave.open(p, "rb") as w:
            n = w.getnframes()
        pairs.append((name, ln, b, n))

match = sum(1 for _, _, b, n in pairs if b == n)
print(f"共 {len(pairs)} 条")
print(f"字段 b == 解码样本数 的: {match} 条")
print(f"字段 b 的范围: {min(b for _,_,b,_ in pairs)} ~ {max(b for _,_,b,_ in pairs)}")

print(f"\n{'文件':10} {'字节':>7} {'字段b':>9} {'解码样本':>9} {'差值':>8}")
for name, ln, b, n in pairs[:6]:
    print(f"{name:10} {ln:7} {b:9} {n:9} {b-n:8}")

# 差值的分布
diffs = {}
for _, _, b, n in pairs:
    diffs[b - n] = diffs.get(b - n, 0) + 1
print("\n差值分布（字段b - 解码样本）:")
for d, c in sorted(diffs.items(), key=lambda kv: -kv[1])[:6]:
    print(f"  差 {d:6} 样本: {c} 条")
