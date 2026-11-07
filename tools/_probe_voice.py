#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""探测 BBCF 语音包结构。"""
import os
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

DATA = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Sound\Voice"

for fn in ("vbtl_jn_0.pac", "vbtl_jn_1.pac", "vbtl_ma_jn.pac", "vbtldb_jn_0.pac"):
    p = os.path.join(DATA, fn)
    if not os.path.exists(p):
        print("缺失", fn)
        continue
    inner = unwrap(open(p, "rb").read())
    try:
        entries = list(iter_fpac(inner))
    except Exception:
        print(f"{fn}: 不是 FPAC（头 {inner[:8].hex(' ')}）")
        continue
    print(f"=== {fn}  条目 {len(entries)}  ===")
    for name, blob in entries[:6]:
        magic = blob[:4]
        print(f"   {name:28} {len(blob):>8}B  头={blob[:8].hex(' ')}  ascii={magic}")
    print()
