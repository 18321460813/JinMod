#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把时长写进 fixed 里的文件名（保留已有中文标注和原始编号），并生成还原映射。"""
import csv
import os
import re
import wave

F = r"C:\dev\JinMod\art_src\reference\jin\voice\fixed"
MAP = os.path.join(F, "重命名映射.csv")


def dur(path):
    with wave.open(path, "rb") as w:
        return w.getnframes() / w.getframerate()


files = sorted(f for f in os.listdir(F) if f.endswith(".wav"))
rows = []
renamed = 0
skipped = 0

for f in files:
    base = f[:-4]
    if re.search(r"（\d+\.\d+s）$", base):
        skipped += 1
        continue

    # 去掉已有的时长标注，再拼新的
    base = re.sub(r"（\d+\.\d+s）", "", base)
    d = dur(os.path.join(F, f))
    new_base = f"{base}（{d:.2f}s）"
    src = os.path.join(F, f)
    dst = os.path.join(F, new_base + ".wav")
    if os.path.exists(dst):
        skipped += 1
        continue
    os.rename(src, dst)
    rows.append((f, new_base + ".wav"))
    renamed += 1

with open(MAP, "w", encoding="utf-8-sig", newline="") as fh:
    w = csv.writer(fh)
    w.writerow(["原文件名", "新文件名"])
    for a, b in rows:
        w.writerow([a, b])

print(f"重命名 {renamed} 个，跳过 {skipped} 个")
print(f"映射表: {MAP}")
print("\n示例:")
for a, b in rows[:6]:
    print(f"  {a}  ->  {b}")
