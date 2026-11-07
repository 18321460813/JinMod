#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""扫描 XWB 数据区，识别音频编码。"""
import os

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
d = open(os.path.join(OUT, "vbtl_jn_0.xwb"), "rb").read()

magics = {
    b"RIFF": "WAV",
    b" OggS": "OGG",
    b"(c)CRI": "CRI/ADX",
    b"\x80\x00": "ADX 头",
    b"fmt ": "fmt chunk",
    b"data": "data chunk",
    b"XMA2": "XMA2",
    b"WAVE": "WAVE",
}
print("魔术字扫描:")
for m, label in magics.items():
    print(f"  {label:10} {m!r}: {d.count(m)} 次")

# 找 0x0161 (WMA2) / 0x0002 (ADPCM) / 0x0001 (PCM) 的小端 2 字节模式
for tag, label in ((b"\x61\x01", "WMAv2(0x0161)"), (b"\x02\x00", "ADPCM(2)"), (b"\x01\x00", "PCM(1)")):
    print(f"  {label:16}: {d.count(tag)} 次")

# 打印 0xBB8(3000) 与 0xC4C(3148) 之间的内容（可能是波形元数据）
print("\n0xBB8 - 0xC4C (波形元数据?) 全部 u32:")
import struct
for off in range(3000, 3148, 4):
    print(f"  {off:04X}: {struct.unpack_from('<I', d, off)[0]}")
