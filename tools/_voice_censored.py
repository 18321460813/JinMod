#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""查看带 (c) 标记的语音及其同编号的其它版本。"""
import os
import wave

V = r"C:\dev\JinMod\art_src\reference\jin\voice"


def dur(name):
    with wave.open(os.path.join(V, name), "rb") as w:
        return w.getnframes() / w.getframerate()


files = sorted(f for f in os.listdir(V) if f.endswith(".wav"))
censored = [f for f in files if "(c)" in f]
print(f"带 (c) 标记: {len(censored)} 个")
for f in censored:
    print(f"  {f[:-4]:18} {dur(f):.2f}s")

print("\n同编号的所有版本:")
for base in ("jn407", "jn408", "jn412", "jn413", "jn414", "jn415"):
    row = [f"{f[:-4]}={dur(f):.2f}s" for f in files if f.startswith(base)]
    print("  " + "   ".join(row))
