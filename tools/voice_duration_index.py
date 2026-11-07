#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用当前文件名（已含时长与标注）重建索引。"""
import os
import re
import wave

F = r"C:\dev\JinMod\art_src\reference\jin\voice\fixed"


def dur(p):
    with wave.open(p, "rb") as w:
        return w.getnframes() / w.getframerate()


rows = []
for f in sorted(os.listdir(F)):
    if not f.endswith(".wav"):
        continue
    p = os.path.join(F, f)
    base = f[:-4]
    m = re.match(r"(jn\d{3}[a-z])(.*?)（(\d+\.\d+)s）$", base)
    if m:
        code, note = m.group(1), m.group(2).strip("（） ")
    else:
        code, note = base, ""
    rows.append((base, code, note, dur(p), os.path.getsize(p) / 1024))

lines = ["# 战斗语音时长索引", "", f"共 {len(rows)} 条。", ""]
lines += ["## 按编号", "", "| 文件 | 时长 | 大小 |", "|---|---|---|"]
for base, code, note, d, kb in rows:
    lines.append(f"| {base} | {d:.2f}s | {kb:.0f} KB |")

lines += ["", "## 按时长从长到短（长的一般是完整台词）", "", "| 文件 | 时长 | 大小 |", "|---|---|---|"]
for base, code, note, d, kb in sorted(rows, key=lambda r: -r[3]):
    lines.append(f"| {base} | {d:.2f}s | {kb:.0f} KB |")

lines += ["", "## 已标注的", "", "| 文件 | 标注 |", "|---|---|"]
notes = [(b, n) for b, c, n, d, k in rows if n]
if notes:
    for b, n in notes:
        lines.append(f"| {b} | {n} |")
else:
    lines.append("| （暂无） | |")

open(os.path.join(F, "时长索引.md"), "w", encoding="utf-8").write("\n".join(lines) + "\n")

durs = [r[3] for r in rows]
print(f"共 {len(rows)} 条")
print(f"时长 {min(durs):.2f}s ~ {max(durs):.2f}s，中位 {sorted(durs)[len(durs)//2]:.2f}s")
print(f"已标注 {len(notes)} 条: {[n for _, n in notes]}")
