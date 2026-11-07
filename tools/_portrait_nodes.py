#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从游戏 pck 的文本场景里，找出所有 Portrait 节点的尺寸定义。"""
import re

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"

# 先定位 NCard 场景片段，再解析所有 Portrait* 节点
found = []
with open(PCK, "rb") as fh:
    # 只扫前面命中过的区域附近，并额外找 "CardContainer/Portrait"
    fh.seek(0x75c2b000)
    blob = fh.read(0x20000)

txt = blob.decode("utf-8", "replace")

pattern = re.compile(r'\[node name="([^"]+)" type="TextureRect"[^\]]*\]\n(.*?)(?=\n\[node|\Z)', re.S)
for m in pattern.finditer(txt):
    name, body = m.group(1), m.group(2)
    if "Portrait" not in name:
        continue
    def num(key):
        mm = re.search(rf"{key} = (-?[0-9.]+)", body)
        return float(mm.group(1)) if mm else None
    l, t, r, b = num("offset_left"), num("offset_top"), num("offset_right"), num("offset_bottom")
    if None in (l, t, r, b):
        continue
    w, h = r - l, b - t
    ae = num("anchor_right")
    sm = num("stretch_mode")
    sc = re.search(r"scale = Vector2\((-?[0-9.]+), (-?[0-9.]+)\)", body)
    scale = (float(sc.group(1)), float(sc.group(2))) if sc else (1.0, 1.0)
    print(f"{name:22} offset {l:7.1f},{t:7.1f} .. {r:7.1f},{b:7.1f}  "
          f"→ {w:6.1f} x {h:6.1f}  aspect {w/h:.3f}  scale {scale}  stretch_mode={sm}")
