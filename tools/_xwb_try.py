#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从 0x60 起按 24 字节读条目，验证是否单调递增且覆盖整个数据区。"""
import os
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
d = open(os.path.join(OUT, "vbtl_jn_0.xwb"), "rb").read()
DATA_START = 6400

for base in (0x60, 0x40, 0x20 + 24, 0x38 + 24):
    print(f"=== 从 {hex(base)} 读取 ===")
    pos = base
    rows = []
    while pos + 24 <= 3300:
        a, b, c, off, ln, e = struct.unpack_from("<6I", d, pos)
        rows.append((off, ln))
        if len(rows) >= 8:
            break
        pos += 24
    for i, (off, ln) in enumerate(rows):
        print(f"  #{i}: off={off} len={ln}")
    print()
