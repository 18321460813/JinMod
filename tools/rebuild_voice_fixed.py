#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""重建 fixed：恢复为逐条解码（正确方法），并带上时长、标注、完整标记。"""
import os
import re
import shutil
import subprocess
import wave

import numpy as np

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
F = r"C:\dev\JinMod\art_src\reference\jin\voice\fixed"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice_raw\_rebuild"
CLI = r"C:\dev\JinMod\tools\vgmstream\vgmstream-cli.exe"

# 用户已有标注
ANNOT = {"jn008a": "受击", "jn009a": "整理手套"}

# 用户已确认完整
marked = set()
note = os.path.join(F, "已确认完整.txt")
if os.path.exists(note):
    for line in open(note, encoding="utf-8"):
        m = re.match(r"-\s*(jn\d{3}[a-z])", line.strip())
        if m:
            marked.add(m.group(1))

os.makedirs(TMP, exist_ok=True)
if os.path.isdir(F):
    for f in os.listdir(F):
        if f.endswith(".wav"):
            os.remove(os.path.join(F, f))
else:
    os.makedirs(F, exist_ok=True)

total = 0
for bank in ("vbtl_jn_0.xwb", "vbtl_jn_1.xwb"):
    src = os.path.join(RAW, bank)
    if not os.path.exists(src):
        print("缺少", bank)
        continue
    sub = os.path.join(TMP, os.path.splitext(bank)[0])
    os.makedirs(sub, exist_ok=True)
    r = subprocess.run([CLI, "-S", "0", "-o", os.path.join(sub, "?n.wav"), src],
                       capture_output=True)
    files = [f for f in os.listdir(sub) if f.endswith(".wav")]
    print(f"{bank}: 解出 {len(files)} 条")

    for f in files:
        code = f[:-4]
        code_clean = re.sub(r"\(c\)$", "", code)
        p = os.path.join(sub, f)
        with wave.open(p, "rb") as w:
            dur = w.getnframes() / w.getframerate()
        parts = [code_clean]
        if code_clean in ANNOT:
            parts.append(f"（{ANNOT[code_clean]}）")
        if code_clean in marked:
            parts.append("★")
        parts.append(f"（{dur:.2f}s）")
        dst = os.path.join(F, "".join(parts) + ".wav")
        shutil.move(p, dst)
        total += 1

shutil.rmtree(TMP, ignore_errors=True)
print(f"\n共写入 {total} 条到 fixed")

# 校验音量
silent = 0
for f in os.listdir(F):
    if not f.endswith(".wav"):
        continue
    p = os.path.join(F, f)
    with wave.open(p, "rb") as w:
        pcm = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").astype(np.float32)
    if pcm.size and float(np.sqrt(np.mean(pcm**2))) < 300:
        silent += 1
print(f"静音文件: {silent}")
