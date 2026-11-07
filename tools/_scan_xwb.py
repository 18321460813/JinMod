#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在 XWB 里寻找可用的音频数据（RIFF/WAV 或 ADPCM 块）。"""
import os
import struct

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"


def scan(path):
    d = open(path, "rb").read()
    print(f"=== {os.path.basename(path)}  {len(d)} 字节 ===")

    for magic in (b"RIFF", b"XMA2", b"WAVE", b"\x00\x00\x00\x00"):
        c = d.count(magic)
        if c:
            print(f"  {magic!r} 出现 {c} 次")

    # 找第一个 RIFF 以及它的位置
    idx = d.find(b"RIFF")
    print("  第一个 RIFF 位置:", idx)
    if idx > 0:
        print("  之前 32 字节:", d[max(0, idx-32):idx].hex(" "))
        size = struct.unpack_from("<I", d, idx + 4)[0]
        print("  RIFF 声明大小:", size, "-> 结束于", idx + 8 + size)
        if d[idx+8:idx+12] == b"WAVE":
            print("  确认是 WAVE")
            # 列出 chunk
            pos = idx + 12
            while pos + 8 <= len(d) and pos < idx + 8 + size:
                cid = d[pos:pos+4]
                csz = struct.unpack_from("<I", d, pos + 4)[0]
                print(f"    chunk {cid!r} 大小 {csz}")
                pos += 8 + csz + (csz & 1)
                if cid == b"data":
                    break

    # 统计可能的条目：看 0x60 附近（entry table）结构
    print("\n  偏移 0x60 起 64 字节:")
    for i in range(0x60, 0xA0, 16):
        print(f"    {i:04X}: {d[i:i+16].hex(' ')}")


for fn in ("vbtl_jn_0.xwb",):
    scan(os.path.join(OUT, fn))
