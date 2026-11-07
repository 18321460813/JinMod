#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""查游戏里先古卡是否有专用卡框资源。"""
import re

P = r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll"
d = open(P, "rb").read()
names = {x.decode() for x in re.findall(rb"[A-Za-z0-9_/]{4,60}", d)}

print("含 frame + card 的资源名:")
for n in sorted(x for x in names if "frame" in x.lower() and "card" in x.lower())[:25]:
    print("  ", n)

print("\n含 ancient 且含 card/frame/portrait:")
for n in sorted(x for x in names if "ancient" in x.lower()
                and any(k in x.lower() for k in ("card", "frame", "portrait")))[:25]:
    print("  ", n)
