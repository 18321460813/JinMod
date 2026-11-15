#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""位置补偿：重生成后的帧若整体相对旧帧有左右/上下偏移，按「每个动作一个常数」
平移回去，保证人物位置和以前一致（同时保留帧内错位已被修正的好处）。

做法：逐帧取「最大连通块质心」，和旧帧（备份）比，取**中位数**作为整个动作的偏移，
再把该动作所有帧平移 -中位偏移。中位数 = 不看个别极端帧，保证整体不漂。

用法：python compensate_anim_shift.py [--apply]
      不加 --apply 只打印；加 --apply 才写回。
"""
import argparse
import os
import sys
from collections import deque

from PIL import Image

ANIM = r"C:\dev\JinMod\JinMod\images\charui\anim"
OLD = r"C:\dev\JinMod\art_src\backup_anim_before_redecode"


def biggest_centroid(im):
    mask = im.split()[3]
    w, h = mask.size
    px = mask.load()
    step = 2
    seen = set()
    best = None
    for y in range(0, h, step):
        for x in range(0, w, step):
            if px[x, y] == 0 or (x, y) in seen:
                continue
            q = deque([(x, y)])
            seen.add((x, y))
            n = 0
            sx = sy = 0
            while q:
                cx, cy = q.popleft()
                n += 1
                sx += cx
                sy += cy
                for dx, dy in ((step, 0), (-step, 0), (0, step), (0, -step)):
                    nx, ny = cx + dx, cy + dy
                    if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and px[nx, ny]:
                        seen.add((nx, ny))
                        q.append((nx, ny))
            if best is None or n > best[0]:
                best = (n, sx / n, sy / n)
    return best


def median(vals):
    if not vals:
        return 0.0
    s = sorted(vals)
    return s[len(s) // 2]


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--apply", action="store_true")
    args = ap.parse_args()

    anims = sorted({f.rsplit("_", 1)[0] for f in os.listdir(ANIM) if f.endswith(".png")})
    print(f"{'动作':18s} {'帧':>3s} {'中位dx':>7s} {'中位dy':>7s} {'最大|dx|':>8s}  补偿")
    total_shift = 0
    for anim in anims:
        news = sorted(f for f in os.listdir(ANIM) if f.startswith(anim + "_") and f.endswith(".png"))
        olds = sorted(f for f in os.listdir(OLD) if f.startswith(anim + "_") and f.endswith(".png"))
        if not news or not olds:
            continue
        dxs, dys = [], []
        for nf, of in zip(news, olds):
            ni = Image.open(os.path.join(ANIM, nf)).convert("RGBA")
            oi = Image.open(os.path.join(OLD, of)).convert("RGBA")
            if ni.size != oi.size:
                print(f"{anim:18s} 尺寸变了 {ni.size} vs {oi.size}，跳过")
                dxs = []
                break
            a, b = biggest_centroid(ni), biggest_centroid(oi)
            if a and b:
                dxs.append(a[1] - b[1])
                dys.append(a[2] - b[2])
        if not dxs:
            continue
        mdx, mdy = median(dxs), median(dys)
        sx, sy = -int(round(mdx)), -int(round(mdy))
        worst = max(abs(d) for d in dxs)
        print(f"{anim:18s} {len(dxs):3d} {mdx:7.1f} {mdy:7.1f} {worst:8.1f}  shift=({sx:+d},{sy:+d})")
        if args.apply and (sx or sy):
            total_shift += 1
            for nf in news:
                im = Image.open(os.path.join(ANIM, nf)).convert("RGBA")
                moved = Image.new("RGBA", im.size, (0, 0, 0, 0))
                moved.alpha_composite(im, (sx, sy))
                moved.save(os.path.join(ANIM, nf))

    print(f"需要补偿的动作: {total_shift}" + ("（已写入）" if args.apply else "（仅预览，加 --apply 写入）"))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
