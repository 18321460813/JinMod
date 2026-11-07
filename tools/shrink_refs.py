#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把参考图批量压成 JPEG（长边上限可调），删除原 PNG。

用法:
  python shrink_refs.py --dir <目录> --max-2000 --quality 92
"""
import argparse
import os

from PIL import Image

Image.MAX_IMAGE_PIXELS = None


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dir", required=True)
    ap.add_argument("--max", type=int, default=2000, help="长边上限像素")
    ap.add_argument("--quality", type=int, default=92)
    args = ap.parse_args()

    pngs = [f for f in os.listdir(args.dir) if f.lower().endswith(".png")]
    total_before = sum(os.path.getsize(os.path.join(args.dir, f)) for f in pngs) / 1048576
    print(f"待处理 {len(pngs)} 张，原始合计 {total_before:.1f} MB")

    for i, fn in enumerate(sorted(pngs), 1):
        src = os.path.join(args.dir, fn)
        im = Image.open(src).convert("RGB")
        w, h = im.size
        long_edge = max(w, h)
        if long_edge > args.max:
            scale = args.max / long_edge
            im = im.resize((max(1, int(w * scale)), max(1, int(h * scale))), Image.LANCZOS)
        dst = os.path.join(args.dir, os.path.splitext(fn)[0] + ".jpg")
        im.save(dst, "JPEG", quality=args.quality, optimize=True, progressive=True)
        os.remove(src)
        if i % 20 == 0 or i == len(pngs):
            print(f"  {i}/{len(pngs)}")

    jpgs = [f for f in os.listdir(args.dir) if f.lower().endswith(".jpg")]
    total_after = sum(os.path.getsize(os.path.join(args.dir, f)) for f in jpgs) / 1048576
    print(f"完成：{len(jpgs)} 张 JPEG，合计 {total_after:.1f} MB（原 {total_before:.1f} MB）")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
