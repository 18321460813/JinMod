#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""XSB 里 WAVEBANKFORMAT 是按 u32 存的，用 6 个 u32 一组扫描。"""
import os
import struct

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
RATES = (8000, 11025, 16000, 22050, 24000, 32000, 37800, 44100, 48000)

for fn in ("vbtl_jn_0.xsb", "vbtl_jn_0.xwb"):
    d = open(os.path.join(RAW, fn), "rb").read()
    print(f"=== {os.path.basename(fn)} ===")
    hits = 0
    for i in range(0, len(d) - 24, 4):
        tag, ch, rate, avg, align, bits = struct.unpack_from("<6I", d, i)
        if rate in RATES and ch in (1, 2) and tag in (1, 2, 0x11, 0x69, 0x161) and 0 < align <= 65536:
            print(f"  @{i:#06x}  tag={tag} ch={ch} rate={rate} avg={avg} align={align} bits={bits}")
            hits += 1
            if hits > 6:
                break
    if hits == 0:
        print("  未找到")
    print()
