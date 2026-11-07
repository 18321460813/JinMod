#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""分析 XSB（SDBK）里的语音名字与波形格式信息。"""
import os
import re
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
p = os.path.join(OUT, "vbtl_jn_0.xsb")
d = open(p, "rb").read()

print("大小:", len(d))
print("头部 u32:")
for i in range(0, 0x40, 4):
    print(f"  +{i:02X}: {struct.unpack_from('<I', d, i)[0]}")

print("\nASCII 字符串:")
for m in re.finditer(rb"[\x20-\x7e]{3,40}", d):
    s = m.group().decode("latin1")
    print(f"  {m.start():04X}: {s}")
