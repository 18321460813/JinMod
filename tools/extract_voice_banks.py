#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""导出琴恩其它的语音包（ma / mi / su）。"""
import os
import subprocess
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Sound\Voice"
RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
OUT = r"C:\dev\JinMod\art_src\reference\jin\voice"
CLI = r"C:\dev\JinMod\tools\vgmstream\vgmstream-cli.exe"

for pac in ("vbtl_ma_jn.pac", "vbtl_mi_jn.pac", "vbtl_su_jn.pac"):
    src = os.path.join(GAME, pac)
    if not os.path.exists(src):
        print("缺失", pac)
        continue
    tag = pac.replace("vbtl_", "").replace("_jn.pac", "")
    inner = unwrap(open(src, "rb").read())
    xwb = None
    for name, blob in iter_fpac(inner):
        dst = os.path.join(RAW, name)
        open(dst, "wb").write(blob)
        if name.lower().endswith(".xwb"):
            xwb = dst
    if not xwb:
        print(f"{pac}: 没有 xwb")
        continue

    sub = os.path.join(OUT, tag)
    os.makedirs(sub, exist_ok=True)
    for f in os.listdir(sub):
        if f.endswith(".wav"):
            os.remove(os.path.join(sub, f))

    print(f"导出 {pac} -> {tag}\\")
    r = subprocess.run([CLI, "-S", "0", "-o", os.path.join(sub, "?n.wav"), xwb],
                       capture_output=True)
    files = [f for f in os.listdir(sub) if f.endswith(".wav")]
    print(f"  {len(files)} 条")

print("\n完成")
