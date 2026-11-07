#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在所有语音包里查找某个语音 ID 是否还有其它（更长）版本。"""
import glob
import os
import re
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Sound\Voice"
TARGETS = ("jn010a", "jn000b", "jn202b", "jn254b")

pacs = []
for sub in ("", "subvoice", "actvoice1", "actvoice2", "actvoice3"):
    pacs += glob.glob(os.path.join(GAME, sub, "*.pac"))

print(f"扫描 {len(pacs)} 个语音包，查找 {', '.join(TARGETS)}\n")
for p in pacs:
    try:
        inner = unwrap(open(p, "rb").read())
        blobs = list(iter_fpac(inner))
    except Exception:
        continue
    blob = blobs[0][1] if blobs else b""
    if blob[:4] != b"SDBK":
        continue
    names = {m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", blob)}
    hit = [t for t in TARGETS if t in names]
    if hit:
        print(f"  {os.path.relpath(p, GAME):40} 含 {hit}")
