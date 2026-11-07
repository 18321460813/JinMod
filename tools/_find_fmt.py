#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在 xsb/xwb 里寻找 WAVEFORMATEX 结构（编码、声道、采样率、块对齐）。"""
import os
import struct

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"

RATES = (8000, 11025, 16000, 22050, 32000, 37800, 44100, 48000)
TAGS = {1: "PCM", 2: "MSADPCM", 0x11: "IMA", 0x61: "IMA?", 0x69: "XBOX", 0x161: "WMA2", 0xA: "WMA?", 0x161: "WMA2"}


def scan(path):
    d = open(path, "rb").read()
    print(f"=== {os.path.basename(path)}  {len(d)} 字节 ===")
    for i in range(len(d) - 16):
        tag, ch, rate = struct.unpack_from("<HHI", d, i)
        if rate in RATES and 1 <= ch <= 2 and tag in TAGS:
            byte_rate, align, bits = struct.unpack_from("<HHI", d, i + 8)
            if 0 < align <= 8192:
                print(f"  @{i:#06x}  tag={TAGS[tag]}({tag})  ch={ch}  rate={rate}  "
                      f"byteRate={byte_rate}  blockAlign={align}  bits={bits}")
    print()


for fn in ("vbtl_jn_0.xsb", "vbtl_jn_0.xwb"):
    scan(os.path.join(RAW, fn))
