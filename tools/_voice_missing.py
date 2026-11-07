#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""核对导出是否漏条：名字数、波形数、实际文件数。"""
import os
import re
import struct
import wave

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
HASH = struct.pack("<I", 0x31958887)

all_names = []
for bank, xsb in (("vbtl_jn_0.xwb", "vbtl_jn_0.xsb"), ("vbtl_jn_1.xwb", "vbtl_jn_1.xsb")):
    d = open(os.path.join(RAW, bank), "rb").read()
    names = [m.group().decode("latin1") for m in re.finditer(rb"jn[0-9]{3}[a-z]", open(os.path.join(RAW, xsb), "rb").read())]
    cnt = sum(1 for m in re.finditer(re.escape(HASH), d) if m.start() >= 8)
    print(f"{bank}: 名字 {len(names)}  哈希记录 {cnt}")
    all_names += names

wavs = {f[:-4] for f in os.listdir(VOICE) if f.endswith(".wav")}
print(f"\n名字总数 {len(all_names)}，唯一 {len(set(all_names))}")
print(f"实际 wav 文件 {len(wavs)}")

missing = [n for n in all_names if n not in wavs]
print(f"缺文件的条目 {len(missing)}: {missing[:10]}")
extra = sorted(wavs - set(all_names))
print(f"多余的 wav {len(extra)}: {extra[:10]}")

# 时长合计
raw_total = 0
got_total = 0
for bank, xsb in (("vbtl_jn_0.xwb", "vbtl_jn_0.xsb"), ("vbtl_jn_1.xwb", "vbtl_jn_1.xsb")):
    d = open(os.path.join(RAW, bank), "rb").read()
    recs = []
    for m in re.finditer(re.escape(HASH), d):
        base = m.start() - 8
        if base < 0 or base + 24 > len(d):
            continue
        a, b, c, off, ln, e = struct.unpack_from("<6I", d, base)
        if c == 0x31958887:
            recs.append(b)
    raw_total += sum(b // 16 for b in sorted(recs))
for n in all_names:
    p = os.path.join(VOICE, n + ".wav")
    if os.path.exists(p):
        with wave.open(p, "rb") as w:
            got_total += w.getnframes()

print(f"\n声明样本合计 {raw_total} ({raw_total/44100:.1f}s)")
print(f"实际样本合计 {got_total} ({got_total/44100:.1f}s)")
print(f"差值 {raw_total - got_total} 样本 ({(raw_total-got_total)/44100:.1f}s)")
