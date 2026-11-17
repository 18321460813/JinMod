#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""批量解包 BBCF 剧情 CG 的彩色版（来自 data/Gallery/scene_*.pac）。

结构：sceneXXX_S01.pac → FPAC → fhd_ads.pac(FPAC) → 一个或多个 .hip
处理：解出每个 hip → 裁掉上下/左右黑边 → 存成 <pac名>[_层后缀].png

用法：python extract_story_cgs.py [--outdir 目录] [--limit N]
"""
import argparse
import os
import sys

from PIL import Image

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, hip_to_png  # noqa: E402

GALLERY = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Gallery"
OUT = r"C:\dev\JinMod\art_src\reference\story_cg"


def trim_black(im: Image.Image) -> Image.Image:
    """去掉四周纯黑/全透明的边（CG 在 2048x2048 画布上是上下带黑边的）。"""
    w, h = im.size
    rgb = im.convert("RGB")
    px = rgb.load()
    alpha = im.split()[3].load() if im.mode == "RGBA" else None

    def row_has(y):
        for x in range(0, w, 8):
            if alpha is not None and alpha[x, y] < 8:
                continue
            r, g, b = px[x, y]
            if r + g + b > 24:
                return True
        return False

    def col_has(x):
        for y in range(0, h, 8):
            if alpha is not None and alpha[x, y] < 8:
                continue
            r, g, b = px[x, y]
            if r + g + b > 24:
                return True
        return False

    top = next((y for y in range(h) if row_has(y)), 0)
    bot = next((y for y in range(h - 1, -1, -1) if row_has(y)), h - 1)
    left = next((x for x in range(w) if col_has(x)), 0)
    right = next((x for x in range(w - 1, -1, -1) if col_has(x)), w - 1)
    if bot <= top or right <= left:
        return im
    return im.crop((left, top, right + 1, bot + 1))


def extract(pac_path: str, outdir: str, base: str) -> int:
    data = unwrap(open(pac_path, "rb").read())
    saved = 0
    for name, blob in iter_fpac(data):
        inner = unwrap(blob)
        if inner[:4] != b"FPAC":
            layers = [(name, inner)]
        else:
            layers = list(iter_fpac(inner))
        for layer_name, layer in layers:
            if layer[:4] != b"HIP\x00":
                continue
            im = hip_to_png(layer)
            im = trim_black(im)
            # 多层时加后缀（_b 之类），单层直接用 pac 名
            suffix = ""
            stem = os.path.splitext(layer_name)[0]
            if len(layers) > 1 and stem != base:
                suffix = "_" + stem.replace(base + "_", "")
            out = os.path.join(outdir, f"{base}{suffix}.png")
            im.save(out)
            saved += 1
            print(f"  ✓ {os.path.basename(out):40s} {im.size[0]}x{im.size[1]}")
    return saved


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--outdir", default=OUT)
    ap.add_argument("--limit", type=int, default=0)
    args = ap.parse_args()

    os.makedirs(args.outdir, exist_ok=True)
    paks = sorted(f for f in os.listdir(GALLERY) if f.startswith("scene") and f.endswith(".pac"))
    if args.limit:
        paks = paks[: args.limit]
    print(f"待解包：{len(paks)} 个 CG")

    total = 0
    for i, fn in enumerate(paks, 1):
        base = os.path.splitext(fn)[0]
        try:
            n = extract(os.path.join(GALLERY, fn), args.outdir, base)
            total += n
        except Exception as e:
            print(f"  ✗ {fn}: {e}")
        if i % 10 == 0:
            print(f"…已处理 {i}/{len(paks)}")

    print(f"完成：{total} 张图 → {args.outdir}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
