#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""确认用户标记 (c) 的 9 条在 fixed 里是否都有对应（按原始编号）。"""
import os
import re
import wave

import numpy as np

V = r"C:\dev\JinMod\art_src\reference\jin\voice"
F = os.path.join(V, "fixed")

marked = sorted(f for f in os.listdir(V) if f.endswith(".wav") and "(c)" in f)
print(f"标记 (c) 的文件 {len(marked)} 个\n")
print(f"{'标记文件':18} {'时长':>6} {'fixed 对应':16} {'时长':>6} {'样本一致':>8}")


def load(p):
    with wave.open(p, "rb") as w:
        return np.frombuffer(w.readframes(w.getnframes()), dtype="<i2"), w.getnframes() / w.getframerate()


for f in marked:
    # jn407b(c).wav -> jn407b
    plain = re.sub(r"\(c\)", "", f)[:-4]
    fp = os.path.join(F, plain + ".wav")
    a, da = load(os.path.join(V, f))
    if not os.path.exists(fp):
        print(f"{f:18} {da:6.2f} {'缺失':16}")
        continue
    b, db = load(fp)
    same = a.size == b.size and np.array_equal(a, b)
    print(f"{f:18} {da:6.2f} {plain + '.wav':16} {db:6.2f} {str(same):>8}")

print(f"\nfixed 目录文件数: {len([x for x in os.listdir(F) if x.endswith('.wav')])}")
