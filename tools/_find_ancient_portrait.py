#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在游戏 pck 里找 NCard 场景中的 AncientPortrait 节点，读取其尺寸。"""
PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
NEEDLE = b"AncientPortrait"

hits = []
with open(PCK, "rb") as fh:
    chunk_size = 8 * 1024 * 1024
    prev_tail = b""
    pos = 0
    while True:
        chunk = fh.read(chunk_size)
        if not chunk:
            break
        buf = prev_tail + chunk
        start = 0
        while True:
            i = buf.find(NEEDLE, start)
            if i < 0:
                break
            hits.append(pos - len(prev_tail) + i)
            start = i + 1
            if len(hits) >= 6:
                break
        prev_tail = buf[-64:]
        pos += len(chunk)
        if len(hits) >= 6:
            break

print(f"命中 {len(hits)} 处：{[hex(h) for h in hits]}")

with open(PCK, "rb") as fh:
    for h in hits[:3]:
        fh.seek(max(0, h - 600))
        data = fh.read(1400)
        try:
            txt = data.decode("utf-8", "replace")
        except Exception:
            continue
        if sum(ch.isprintable() or ch in "\r\n\t" for ch in txt) < len(txt) * 0.85:
            print(f"\n@{hex(h)} 看起来不是文本场景")
            continue
        print(f"\n=== @{hex(h)} 附近文本 ===")
        idx = txt.find("AncientPortrait")
        print(txt[max(0, idx-500): idx+700])
