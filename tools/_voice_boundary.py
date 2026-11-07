#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检查每条「声明结束点」之后紧接着的音频：静音（说明真的结束）还是仍有声音。"""
import os
import re
import shutil
import struct
import subprocess
import wave

import numpy as np

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice_raw\_bound_tmp"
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
        entries.append((base, off, ln, b))
entries.sort()

total_bytes = sum(ln for _, _, ln, _ in entries)
total_samples = sum(b // 16 for _, _, _, b in entries)

work = os.path.join(TMP, "_w.xwb")
shutil.copyfile(bank, work)
with open(work, "r+b") as fh:
    fh.seek(entries[0][0] + 12)
    fh.write(struct.pack("<II", entries[0][1], total_bytes))
    fh.seek(entries[0][0] + 4)
    fh.write(struct.pack("<I", total_samples * 16))

out = os.path.join(TMP, "_w.wav")
r = subprocess.run([CLI, "-s", "1", "-o", out, work], capture_output=True)
with wave.open(out, "rb") as w:
    pcm = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2").astype(np.float32)

pos = 0
rows = []
for (_, _, _, b), name in zip(entries, names):
    n = b // 16
    end = pos + n
    before = pcm[max(0, end - 1500):end]
    after = pcm[end:min(pcm.size, end + 1500)]
    peak = np.abs(pcm[max(0, pos):end]).max() + 1e-9
    mb = float(np.abs(before).max()) if before.size else 0.0
    ma = float(np.abs(after).max()) if after.size else 0.0
    rows.append((name, n, mb / peak, ma / peak))
    pos = end

high_after = [r for r in rows if r[3] > 0.15]
print(f"共 {len(rows)} 条；声明结束点之后仍有明显声音（>15% 峰值）的：{len(high_after)} 条")
print(f"\n{'文件':10} {'时长':>6} {'结束前能量':>10} {'结束后能量':>10}")
for name, n, before, after in rows[:15]:
    flag = "  ← 后面还有声音" if after > 0.15 else ""
    print(f"{name:10} {n/44100:6.2f} {before:10.3f} {after:10.3f}{flag}")

if high_after:
    print("\n最明显的 8 条:")
    for name, n, before, after in sorted(high_after, key=lambda r: -r[3])[:8]:
        print(f"  {name:10} {n/44100:5.2f}s  结束后能量 {after:.2f}")
shutil.rmtree(TMP, ignore_errors=True)
