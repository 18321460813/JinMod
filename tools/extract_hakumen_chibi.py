#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""解包白面 Q 版：处理 pac 里再套 pac 的结构。"""
import os
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png  # noqa: E402

GAL = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Gallery"
SRC = os.path.join(GAL, "art_chibi_10ha.pac")
PAL = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char\char_ha_pal.pac"
OUTDIR = r"C:\dev\JinMod\art_src\reference\hakumen"
os.makedirs(OUTDIR, exist_ok=True)

pals = iter_hpl(PAL)
pal_data = list(pals.values())[0]
print(f"调色板条目 {len(pals)}，使用第一个 {list(pals)[0]}")

inner = unwrap(open(SRC, "rb").read())
entries = list(iter_fpac(inner))

layers = []
for name, blob in entries:
    if blob[:4] == b"FPAC":
        print(f"  {name} 是嵌套 FPAC，继续展开")
        for n2, b2 in iter_fpac(blob):
            print(f"    {n2}  {len(b2)} 字节  头={b2[:4]}")
            if n2.lower().endswith(".hip"):
                img = hip_to_png(b2, pal_data)
                layers.append((n2, img))
    elif name.lower().endswith(".hip"):
        layers.append((name, hip_to_png(blob, pal_data)))

print(f"\n得到 {len(layers)} 层图像")
for name, img in layers:
    bb = img.getchannel("A").getbbox()
    print(f"  {name}: {img.size} 内容 {bb}")
    out = os.path.join(OUTDIR, "ha_" + os.path.splitext(name)[0] + ".png")
    img.save(out)

# 合并所有层成一张（Q 版通常是单层，保险起见）
if layers:
    w = max(im.width for _, im in layers)
    h = max(im.height for _, im in layers)
    merged = layers[0][1].copy()
    for _, im in layers[1:]:
        merged.alpha_composite(im, (0, 0))
    bb = merged.getchannel("A").getbbox()
    if bb:
        merged = merged.crop(bb)
    merged.save(os.path.join(OUTDIR, "hakumen_chibi.png"))
    print(f"\n合并结果: {merged.size} -> hakumen_chibi.png")
