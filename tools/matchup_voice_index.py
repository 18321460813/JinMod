#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""对战语音：统计时长并生成索引。"""
import glob
import os
import wave
from collections import Counter

import numpy as np

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice\matchup"
files = sorted(glob.glob(os.path.join(OUT, "**", "*.wav"), recursive=True))

rows = []
for p in files:
    with wave.open(p, "rb") as w:
        dur = w.getnframes() / w.getframerate()
    bank = os.path.basename(os.path.dirname(p))
    rows.append((bank, os.path.basename(p), dur))

durs = np.array([r[2] for r in rows])
print(f"共 {len(rows)} 条，合计 {durs.sum():.1f} 秒")
print(f"时长：最短 {durs.min():.2f}s，中位 {np.median(durs):.2f}s，最长 {durs.max():.2f}s")

buckets = Counter()
for d in durs:
    if d < 1:
        buckets["<1s（短喊话）"] += 1
    elif d < 2:
        buckets["1~2s"] += 1
    elif d < 3.5:
        buckets["2~3.5s"] += 1
    else:
        buckets["3.5s+（完整台词）"] += 1
print("\n时长分布:")
for k in ("<1s（短喊话）", "1~2s", "2~3.5s", "3.5s+（完整台词）"):
    print(f"  {k:16} {buckets.get(k,0)} 条")

print("\n最长的 10 条:")
for bank, name, dur in sorted(rows, key=lambda t: -t[2])[:10]:
    print(f"  {dur:5.2f}s  {bank}/{name}")

idx = os.path.join(OUT, "对战语音索引.md")
with open(idx, "w", encoding="utf-8") as fh:
    fh.write("# 琴恩 对战语音清单\n\n")
    fh.write(f"共 {len(rows)} 条，合计 {durs.sum():.1f} 秒。\n\n")
    fh.write("| 语音包 | 文件 | 时长 |\n|---|---|---|\n")
    for bank, name, dur in sorted(rows, key=lambda t: (t[0], t[1])):
        fh.write(f"| {bank} | {name} | {dur:.2f}s |\n")
print(f"\n索引: {idx}")
