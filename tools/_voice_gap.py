#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""逐条对比「声明时长」与「解码时长」，定位被截断的部分。"""
import os
import re
import struct
import wave
from collections import Counter

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
DATA_START = 6400
HASH = struct.pack("<I", 0x31958887)

rows = []
for bank, xsb in (("vbtl_jn_0.xwb", "vbtl_jn_0.xsb"), ("vbtl_jn_1.xwb", "vbtl_jn_1.xsb")):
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
    for name, (off, ln, b) in zip(names, recs):
        p = os.path.join(VOICE, name + ".wav")
        if not os.path.exists(p):
            continue
        with wave.open(p, "rb") as w:
            n = w.getnframes()
        rows.append((name, b, b // 16, n))

print(f"共 {len(rows)} 条")
diffs = Counter(r[2] - r[3] for r in rows)
print("\n差值（声明 - 解码）分布:")
for d, c in sorted(diffs.items(), key=lambda kv: -kv[1])[:8]:
    print(f"  差 {d:6} 样本 ({d/44.1:.0f} ms): {c} 条")

exact = sum(1 for r in rows if r[2] == r[3])
print(f"\n完全一致的: {exact} 条")

print("\n差值最大的 10 条:")
for name, b, expect, got in sorted(rows, key=lambda r: -(r[2] - r[3]))[:10]:
    print(f"  {name:10} 声明 {expect:6} 实解 {got:6} 差 {expect-got:6} 样本 "
          f"({(expect-got)/44.1:5.0f}ms)")
