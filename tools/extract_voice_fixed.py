#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""正确导出语音：整包连续解码，再按声明时长切分（不会丢尾部）。"""
import os
import re
import shutil
import struct
import subprocess
import wave

import numpy as np

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
OUT = r"C:\dev\JinMod\art_src\reference\jin\voice\fixed"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice_raw\_slice_tmp"
CLI = r"C:\dev\JinMod\tools\vgmstream\vgmstream-cli.exe"
HASH = struct.pack("<I", 0x31958887)

os.makedirs(OUT, exist_ok=True)
os.makedirs(TMP, exist_ok=True)


def load(bank, xsb):
    d = open(bank, "rb").read()
    names = [m.group().decode("latin1")
             for m in re.finditer(rb"jn[0-9]{3}[a-z]", open(xsb, "rb").read())]
    entries = []
    for m in re.finditer(re.escape(HASH), d):
        base = m.start() - 8
        if base < 0 or base + 24 > len(d):
            continue
        a, b, c, off, ln, e = struct.unpack_from("<6I", d, base)
        if c == 0x31958887:
            entries.append((base, off, ln, b))
    entries.sort()
    return d, names, entries


total_written = 0
for bank_name, xsb_name in (("vbtl_jn_0.xwb", "vbtl_jn_0.xsb"),
                            ("vbtl_jn_1.xwb", "vbtl_jn_1.xsb")):
    bank = os.path.join(RAW, bank_name)
    d, names, entries = load(bank, os.path.join(RAW, xsb_name))
    total_bytes = sum(ln for _, _, ln, _ in entries)
    total_samples = sum(b // 16 for _, _, _, b in entries)
    print(f"\n=== {bank_name}: {len(entries)} 条，声明 {total_samples} 样本 ===")

    work = os.path.join(TMP, f"_whole_{bank_name}")
    shutil.copyfile(bank, work)
    base0, off0 = entries[0][0], entries[0][1]
    with open(work, "r+b") as fh:
        fh.seek(base0 + 12)
        fh.write(struct.pack("<II", off0, total_bytes))
        fh.seek(base0 + 4)
        fh.write(struct.pack("<I", total_samples * 16))

    out_wav = os.path.join(TMP, f"_whole_{bank_name}.wav")
    r = subprocess.run([CLI, "-s", "1", "-o", out_wav, work], capture_output=True)
    if r.returncode != 0 or not os.path.exists(out_wav):
        print("  整包解码失败")
        continue

    with wave.open(out_wav, "rb") as w:
        rate = w.getframerate()
        pcm = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").copy()
    print(f"  整包解出 {pcm.size} 样本 ({pcm.size/rate:.1f}s)")

    pos = 0
    written = 0
    for i, ((_, _, _, b), name) in enumerate(zip(entries, names)):
        n = b // 16
        chunk = pcm[pos:pos + n]
        pos += n
        if chunk.size == 0:
            continue
        with wave.open(os.path.join(OUT, name + ".wav"), "wb") as w:
            w.setnchannels(1)
            w.setsampwidth(2)
            w.setframerate(rate)
            w.writeframes(chunk.tobytes())
        written += 1
    total_written += written
    print(f"  切出 {written} 条，剩余未用样本 {pcm.size - pos}")

print(f"\n合计写出 {total_written} 条到 {OUT}")
shutil.rmtree(TMP, ignore_errors=True)
