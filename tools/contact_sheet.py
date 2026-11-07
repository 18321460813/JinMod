#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把参考图生成一张缩略图总览（带页码），方便快速定位。"""
import argparse
import os

from PIL import Image, ImageDraw

Image.MAX_IMAGE_PIXELS = None


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dir", required=True)
    ap.add_argument("--out", default=None)
    ap.add_argument("--cols", type=int, default=10)
    ap.add_argument("--thumb", type=int, default=220)
    args = ap.parse_args()

    files = sorted(f for f in os.listdir(args.dir) if f.lower().endswith((".jpg", ".png")))
    files = [f for f in files if not f.startswith("_")]
    if not files:
        print("目录里没有图片")
        return 1

    cols = args.cols
    rows = (len(files) + cols - 1) // cols
    cell = args.thumb
    pad = 6
    label_h = 18
    sheet = Image.new("RGB", (cols * (cell + pad) + pad, rows * (cell + label_h + pad) + pad), (24, 24, 24))
    draw = ImageDraw.Draw(sheet)

    for i, fn in enumerate(files):
        path = os.path.join(args.dir, fn)
        try:
            im = Image.open(path).convert("RGB")
        except Exception:
            continue
        im.thumbnail((cell, cell), Image.LANCZOS)
        x = pad + (i % cols) * (cell + pad)
        y = pad + (i // cols) * (cell + label_h + pad)
        sheet.paste(im, (x + (cell - im.width) // 2, y + (cell - im.height) // 2))
        draw.text((x + 2, y + cell + 2), fn[:26], fill=(210, 210, 210))

    out = args.out or os.path.join(args.dir, "_总览.jpg")
    sheet.save(out, "JPEG", quality=88, optimize=True)
    print(f"总览已生成: {out}  ({sheet.width}x{sheet.height}, {len(files)} 张)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
