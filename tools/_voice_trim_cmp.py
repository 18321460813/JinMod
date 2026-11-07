#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import os
import wave

V = r"C:\dev\JinMod\art_src\reference\jin\voice"
T = os.path.join(V, "trimmed")


def dur(p):
    with wave.open(p, "rb") as w:
        return w.getnframes() / w.getframerate()


print(f"{'文件':12} {'原始':>7} {'裁剪后':>8} {'差值':>7}")
for n in ("jn010a", "jn000b", "jn202b", "jn254b"):
    a = os.path.join(V, n + ".wav")
    b = os.path.join(T, n + ".wav")
    if os.path.exists(a) and os.path.exists(b):
        print(f"{n:12} {dur(a):7.2f} {dur(b):8.2f} {dur(a)-dur(b):7.2f}")
