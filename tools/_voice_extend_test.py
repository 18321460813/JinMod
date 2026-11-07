#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""验证截断：把某条波的长度字段加长，重新解码，看后面是否还有声音。"""
import os
import re
import shutil
import struct
import subprocess
import wave

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice\_测试"
CLI = r"C:\dev\JinMod\tools\vgmstream\vgmstream-cli.exe"
HASH = struct.pack("<I", 0x31958887)
os.makedirs(TMP, exist_ok=True)

bank = os.path.join(RAW, "vbtl_jn_0.xwb")
xsb = os.path.join(RAW, "vbtl_jn_0.xsb")
d = open(bank, "rb").read()
names = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", open(xsb, "rb").read())]

entries = []
for m in re.finditer(re.escape(HASH), d):
    base = m.start() - 8
    if base < 0 or base + 24 > len(d):
        continue
    a, b, c, off, ln, e = struct.unpack_from("<6I", d, base)
    if c == 0x31958887:
        entries.append((base, off, ln))
entries.sort()

targets = ["jn010a", "jn000b", "jn010a"]
for t in ("jn010a", "jn000b"):
    if t not in names:
        print(f"{t} 不在包 0")
        continue
    idx = names.index(t)
    base, off, ln = entries[idx]
    print(f"\n=== {t}  条目 #{idx}  长度 {ln} ===")

    for extra in (2048, 4096, 8192):
        work = os.path.join(TMP, f"_ext_{t}_{extra}.xwb")
        shutil.copyfile(bank, work)
        with open(work, "r+b") as fh:
            fh.seek(base + 16)
            fh.write(struct.pack("<I", ln + extra))
        out = os.path.join(TMP, f"_ext_{t}_{extra}.wav")
        r = subprocess.run([CLI, "-s", str(idx + 1), "-o", out, work], capture_output=True)
        if r.returncode != 0 or not os.path.exists(out):
            print(f"  +{extra} 字节: 解码失败")
            continue
        with wave.open(out, "rb") as w:
            n = w.getnframes()
            pcm = w.readframes(n)
        import numpy as np
        arr = np.frombuffer(pcm, dtype="<i2").astype(np.float32)
        tail = np.abs(arr[-4410:]).max() if arr.size > 4410 else np.abs(arr).max()
        peak = np.abs(arr).max()
        print(f"  +{extra} 字节: {n} 样本 ({n/44100:.2f}s)  尾部峰值 {tail:.0f}/{peak:.0f}")
