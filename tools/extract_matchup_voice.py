#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""导出琴恩的对战语音（subvoice / actvoice1~3 中含 jn 的包）。"""
import os
import shutil
import subprocess
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Sound\Voice"
OUT = r"C:\dev\JinMod\art_src\reference\jin\voice\matchup"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice_raw\_matchup_tmp"
CLI = r"C:\dev\JinMod\tools\vgmstream\vgmstream-cli.exe"

os.makedirs(OUT, exist_ok=True)
os.makedirs(TMP, exist_ok=True)

banks = []
for sub in ("subvoice", "actvoice1", "actvoice2", "actvoice3"):
    d = os.path.join(GAME, sub)
    if not os.path.isdir(d):
        continue
    for f in os.listdir(d):
        if f.endswith(".pac") and "jn" in f:
            banks.append((sub, os.path.join(d, f)))

banks.sort()
print(f"找到 {len(banks)} 个含 jn 的语音包\n")

total = 0
for sub, path in banks:
    name = os.path.splitext(os.path.basename(path))[0]
    inner = unwrap(open(path, "rb").read())
    xwb = None
    for ename, blob in iter_fpac(inner):
        dst = os.path.join(TMP, ename)
        open(dst, "wb").write(blob)
        if ename.lower().endswith(".xwb"):
            xwb = dst
    if not xwb:
        print(f"  {name}: 无 xwb")
        continue

    sub_out = os.path.join(OUT, f"{sub}_{name}")
    os.makedirs(sub_out, exist_ok=True)
    r = subprocess.run([CLI, "-S", "0", "-o", os.path.join(sub_out, "?n.wav"), xwb],
                       capture_output=True)
    files = [f for f in os.listdir(sub_out) if f.endswith(".wav")]
    total += len(files)
    print(f"  {sub}/{name}: {len(files)} 条")

shutil.rmtree(TMP, ignore_errors=True)
print(f"\n合计 {total} 条，输出到 {OUT}")
