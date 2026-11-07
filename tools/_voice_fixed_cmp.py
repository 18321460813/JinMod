#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""对比「旧导出」与「整包切分」版本：长度、尾部能量。"""
import os
import wave

import numpy as np

OLD = r"C:\dev\JinMod\art_src\reference\jin\voice"
NEW = os.path.join(OLD, "fixed")


def info(path):
    with wave.open(path, "rb") as w:
        n, rate = w.getnframes(), w.getframerate()
        pcm = np.frombuffer(w.readframes(n), dtype="<i2").astype(np.float32)
    peak = np.abs(pcm).max()
    tail = np.abs(pcm[-2000:]).max() / (peak + 1e-9)      # 最后 45ms 的相对能量
    return n / rate, peak, tail, pcm


print(f"{'文件':10} {'旧时长':>7} {'新时长':>7} {'旧尾能量':>9} {'新尾能量':>9} {'样本是否相同':>12}")
for name in ("jn010a", "jn000b", "jn202b", "jn254b", "jn000a", "jn100a"):
    old = os.path.join(OLD, name + ".wav")
    new = os.path.join(NEW, name + ".wav")
    if not (os.path.exists(old) and os.path.exists(new)):
        print(f"{name:10} 缺文件")
        continue
    d1, p1, t1, a1 = info(old)
    d2, p2, t2, a2 = info(new)
    same = a1.size == a2.size and np.array_equal(a1, a2)
    print(f"{name:10} {d1:7.2f} {d2:7.2f} {t1:9.3f} {t2:9.3f} {str(same):>12}")
