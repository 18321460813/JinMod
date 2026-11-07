#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检查每条波的字节区间是否按 WMA 包对齐，以及时长字段之和是否等于数据区总量。"""
import os
import re
import struct
import wave

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
DATA_START = 6400
HASH = struct.pack("<I", 0x31958887)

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

    total_samples = sum(b // 16 for _, _, b in recs)
    total_bytes = sum(ln for _, ln, _ in recs)
    print(f"=== {bank} ===")
    print(f"  条目 {len(recs)}，字节合计 {total_bytes}，时长字段合计 {total_samples} 样本 "
          f"({total_samples/44100:.1f}s)")
    print(f"  数据区大小 {len(d) - DATA_START}")
    print(f"  隐含码率 {total_bytes*8/(total_samples/44100)/1000:.1f} kbps")

    # 解码结果合计
    decoded = 0
    for name in names:
        p = os.path.join(VOICE, name + ".wav")
        if os.path.exists(p):
            with wave.open(p, "rb") as w:
                decoded += w.getnframes()
    print(f"  解码样本合计 {decoded} ({decoded/44100:.1f}s)  差值 {total_samples - decoded}")

    # 字节是否按包对齐：看每个 entry 的 (offset % 4096 / 2048 / 4460)
    for align in (2048, 4096, 4460):
        aligned = sum(1 for off, ln, _ in recs if off % align == 0 and ln % align == 0)
        print(f"  按 {align} 字节对齐的条目: {aligned}/{len(recs)}")
    print()
