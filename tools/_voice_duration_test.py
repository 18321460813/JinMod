#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""改时长字段（每样本=16单位）试探：后面是否还有真实音频。"""
import os
import re
import shutil
import struct
import subprocess
import wave

import numpy as np

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice\_测试"
CLI = r"C:\dev\JinMod\tools\vgmstream\vgmstream-cli.exe"
HASH = struct.pack("<I", 0x31958887)
os.makedirs(TMP, exist_ok=True)


def load(bank, xsb):
    d = open(bank, "rb").read()
    names = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", open(xsb, "rb").read())]
    entries = []
    for m in re.finditer(re.escape(HASH), d):
        base = m.start() - 8
        if base < 0 or base + 24 > len(d):
            continue
        a, b, c, off, ln, e = struct.unpack_from("<6I", d, base)
        if c == 0x31958887:
            entries.append((base, off, ln, b))
    entries.sort()
    return names, entries


for bank_name, xsb_name, target in (("vbtl_jn_0.xwb", "vbtl_jn_0.xsb", "jn010a"),
                                    ("vbtl_jn_1.xwb", "vbtl_jn_1.xsb", "jn000b")):
    bank = os.path.join(RAW, bank_name)
    names, entries = load(bank, os.path.join(RAW, xsb_name))
    if target not in names:
        print(f"{target} 不在 {bank_name}")
        continue
    idx = names.index(target)
    base, off, ln, b = entries[idx]
    print(f"\n=== {target}  条目 #{idx}  声明时长 {b//16} 样本 ({b/16/44100:.2f}s) ===")

    for add_samples in (2048, 4096, 8192):
        work = os.path.join(TMP, f"_dur_{target}_{add_samples}.xwb")
        shutil.copyfile(bank, work)
        with open(work, "r+b") as fh:
            fh.seek(base + 4)
            fh.write(struct.pack("<I", b + add_samples * 16))
        out = os.path.join(TMP, f"_dur_{target}_{add_samples}.wav")
        r = subprocess.run([CLI, "-s", str(idx + 1), "-o", out, work], capture_output=True)
        if r.returncode != 0 or not os.path.exists(out):
            print(f"  +{add_samples} 样本: 失败")
            continue
        with wave.open(out, "rb") as w:
            n = w.getnframes()
            arr = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
        extra = arr[b // 16:] if arr.size > b // 16 else np.array([])
        peak = np.abs(arr).max()
        ex_peak = np.abs(extra).max() if extra.size else 0
        print(f"  +{add_samples} 样本: 总 {n} 样本  尾部额外段峰值 {ex_peak:.0f}（整体峰值 {peak:.0f}）")
