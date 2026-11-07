#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在游戏 pck 里找出所有卡牌立绘节点（含大卡查看界面）的尺寸。"""
import re

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
NEEDLE = b"PortraitCanvasGroup"

hits = []
with open(PCK, "rb") as fh:
    CH = 8 * 1024 * 1024
    prev = b""
    pos = 0
    while True:
        chunk = fh.read(CH)
        if not chunk:
            break
        buf = prev + chunk
        start = 0
        while True:
            i = buf.find(NEEDLE, start)
            if i < 0:
                break
            hits.append(pos - len(prev) + i)
            start = i + 1
        prev = buf[-64:]
        pos += len(chunk)

print(f"PortraitCanvasGroup 出现 {len(hits)} 次: {[hex(h) for h in hits[:10]]}")

NODE = re.compile(r'\[node name="([^"]+)" type="TextureRect"[^\]]*\]\n(.*?)(?=\n\[node|\Z)', re.S)


def num(body, key):
    m = re.search(rf"^{key} = (-?[0-9.]+)", body, re.M)
    return float(m.group(1)) if m else None


def inspect(offset):
    with open(PCK, "rb") as fh:
        fh.seek(max(0, offset - 12000))
        txt = fh.read(30000).decode("utf-8", "replace")
    # 找该区域所属场景名
    scenes = re.findall(r'\[gd_scene load_steps=\d+ format=\d+', txt)
    print(f"\n=== @{hex(offset)} ===")
    for m in NODE.finditer(txt):
        name, body = m.group(1), m.group(2)
        if "Portrait" not in name:
            continue
        l, t, r, b = (num(body, "offset_left"), num(body, "offset_top"),
                      num(body, "offset_right"), num(body, "offset_bottom"))
        if None in (l, t, r, b):
            continue
        w, h = r - l, b - t
        sm = num(body, "stretch_mode")
        sc = re.search(r"scale = Vector2\((-?[0-9.]+), (-?[0-9.]+)\)", body)
        scale = (float(sc.group(1)), float(sc.group(2))) if sc else (1.0, 1.0)
        parent = re.search(r'parent="([^"]*)"', m.group(0))
        print(f"  {name:20} {w:7.1f} x {h:6.1f}  aspect {w/h:5.3f}  "
              f"scale {scale}  stretch={sm}  parent={parent.group(1) if parent else '-'}")


for h in hits[:6]:
    inspect(h)
