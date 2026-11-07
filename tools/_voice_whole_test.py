#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把语音库整包当作一条连续流解码，与逐条导出结果逐样本比对。"""
import os
import re
import shutil
import struct
import subprocess
import wave

import numpy as np

RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
VOICE = r"C:\dev\JinMod\art_src\reference\jin\voice"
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
        entries.append((base, off, ln, b))
entries.sort()

total_bytes = sum(ln for _, _, ln, _ in entries)
total_samples = sum(b // 16 for _, _, _, b in entries)
print(f"包 0：{len(entries)} 条，字节 {total_bytes}，声明样本 {total_samples} ({total_samples/44100:.1f}s)")

# 造一个「单条覆盖整包」的 xwb
work = os.path.join(TMP, "_whole.xwb")
shutil.copyfile(bank, work)
with open(work, "r+b") as fh:
    base0 = entries[0][0]
    off0 = entries[0][1]
    fh.seek(base0 + 12)
    fh.write(struct.pack("<II", off0, total_bytes))
    fh.seek(base0 + 4)
    fh.write(struct.pack("<I", total_samples * 16))

out = os.path.join(TMP, "_whole.wav")
r = subprocess.run([CLI, "-s", "1", "-o", out, work], capture_output=True)
if r.returncode != 0:
    print("整包解码失败")
    print(r.stderr.decode("utf8", "ignore")[-300:])
    raise SystemExit(1)

with wave.open(out, "rb") as w:
    whole = np.frombuffer(w.readframes(w.getnframes()), dtype="<i2")
print(f"整包解码得到 {whole.size} 样本 ({whole.size/44100:.1f}s)")

# 逐条拼起来
parts = []
for name in names:
    p = os.path.join(VOICE, name + ".wav")
    if not os.path.exists(p):
        continue
    with wave.open(p, "rb") as w:
        parts.append(np.frombuffer(w.readframes(w.getnframes()), dtype="<i2"))
joined = np.concatenate(parts)
print(f"逐条拼接 {joined.size} 样本")

n = min(whole.size, joined.size)
if n == 0:
    raise SystemExit(1)
same = np.array_equal(whole[:n], joined[:n])
if same:
    print(f"\n前 {n} 样本完全一致 ✓（逐条导出 == 整包连续流）")
else:
    diff = np.abs(whole[:n].astype(np.int32) - joined[:n].astype(np.int32))
    idx = int(np.argmax(diff > 0)) if np.any(diff > 0) else -1
    print(f"\n存在差异，首个差异样本位置 {idx}（{idx/44100:.2f}s）")
    print(f"  整包 {whole[idx:idx+8]}")
    print(f"  拼接 {joined[idx:idx+8]}")
    print(f"  差异样本数 {np.sum(diff > 0)} / {n}")
