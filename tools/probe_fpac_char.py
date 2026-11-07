#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""按正确布局解析 BBCF FPAC：名字在条目 +0x00，id/offset/size 在 +0x14/+0x18/+0x1C。"""
import struct
import sys
import zlib


def unwrap(data: bytes) -> bytes:
    cur = data
    for _ in range(3):
        if cur[:4] != b"DFAS":
            break
        off = next((i for i in range(8, 96)
                    if cur[i:i + 2] in (b"\x78\x01", b"\x78\x5e", b"\x78\x9c", b"\x78\xda")), -1)
        if off < 0:
            break
        try:
            cur = zlib.decompress(cur[off:])
        except Exception:
            break
    return cur


def iter_fpac(data: bytes):
    base = 0
    if data[:4] != b"FPAC":
        base = 0x48
        if data[base:base + 4] != b"FPAC":
            raise ValueError("not FPAC")
    dstart, total, count = struct.unpack_from("<3I", data, base + 4)
    unk1, strsize, unk3, unk4 = struct.unpack_from("<4I", data, base + 16)
    if count == 0:
        return
    entry_size = (dstart - 0x20) // count
    entries = []
    for i in range(count):
        off = base + 0x20 + i * entry_size
        name = data[off:off + 20].split(b"\x00")[0].decode("latin1", "replace")
        fid, foff, fsize = struct.unpack_from("<3I", data, off + 0x14)
        entries.append((name, foff, fsize, fid))
    for i, (name, foff, fsize, fid) in enumerate(entries):
        start = base + dstart + foff
        end = base + dstart + (entries[i + 1][1] if i + 1 < len(entries) else total - dstart)
        yield name, data[start:end], fsize, fid


for path in sys.argv[1:]:
    print(f"\n=== {path} ===")
    inner = unwrap(open(path, "rb").read())
    entries = list(iter_fpac(inner))
    print(f"条目数: {len(entries)}")
    for name, blob, fsize, fid in entries[:6]:
        mode = struct.unpack_from("<I", blob, 12)[0] if len(blob) >= 16 else -1
        print(f"  {name:24} blob={len(blob):>8} size字段={fsize:>8} id={fid:<4} HIP={blob[:4]} mode={mode}")
    if entries:
        blob = entries[0][1]
        vals = struct.unpack_from("<15I", blob, 4) if len(blob) >= 64 else ()
        print(f"  首条目头字段: {vals[:10]}")
