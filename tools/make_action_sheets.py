#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把动作帧按动作编号拼成序列图（每张图 = 一个动作的所有帧）。

jn000_00.png, jn000_01.png → action_sheets/jn000.png
"""
import argparse
import os
import re
from collections import defaultdict

from PIL import Image

Image.MAX_IMAGE_PIXELS = None


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dir", required=True)
    ap.add_argument("--out", required=True)
    ap.add_argument("--max-frames", type=int, default=0, help="每张序列图最多取几帧；0 = 不限（默认）")
    args = ap.parse_args()

    os.makedirs(args.out, exist_ok=True)
    groups = defaultdict(list)
    for fn in os.listdir(args.dir):
        if not fn.lower().endswith(".png"):
            continue
        m = re.match(r"(.+)_([0-9]+z?)\.png$", fn)
        if not m:
            continue
        groups[m.group(1)].append(fn)

    print(f"动作组数: {len(groups)}")
    made = 0
    for action, files in sorted(groups.items()):
        files.sort()
        if args.max_frames > 0:
            files = files[: args.max_frames]
        imgs = []
        for fn in files:
            try:
                imgs.append(Image.open(os.path.join(args.dir, fn)).convert("RGBA"))
            except Exception:
                continue
        if not imgs:
            continue
        h = max(i.height for i in imgs)
        w = sum(i.width for i in imgs)
        sheet = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        x = 0
        for im in imgs:
            sheet.alpha_composite(im, (x, h - im.height))
            x += im.width
        sheet.save(os.path.join(args.out, action + ".png"), "PNG")
        made += 1

    print(f"生成序列图: {made} 张 -> {args.out}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
