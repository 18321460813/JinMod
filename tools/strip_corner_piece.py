#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""找出并（加 --apply 时）删除动作帧左侧的「游离碎块」——BBCF 口型部件（下半脸）
被解码进 canvas 左边缘造成的。

判定规则（只扫左侧 strip）：
  · 在 x < STRIP 的范围内做连通块标记
  · 某个连通块如果**完全没有碰到 x >= STRIP**（也就是没接上身体主体）→ 视为游离碎块
  · 再要求它足够小（宽 <= 80 且 高 <= 80），避免误删剑/特效这类大块

用法：
  python strip_corner_piece.py            # 只报告
  python strip_corner_piece.py --apply    # 删除并写回（先备份到 _corner_backup/）
"""
import argparse
import os
import shutil

import numpy as np
from PIL import Image

ANIM = r"C:\dev\JinMod\JinMod\images\charui\anim"
STRIP = 260
ALPHA_MIN = 8


def label_strip(alpha: np.ndarray, strip: int):
    """在左侧 strip 内做连通块（8 连通），返回 [(bbox, area)]。
    用按行的 run 合并实现，速度够用。"""
    h, w = alpha.shape
    W = min(strip, w)
    mask = alpha[:, :W] > ALPHA_MIN

    parent = []

    def find(a):
        while parent[a] != a:
            parent[a] = parent[parent[a]]
            a = parent[a]
        return a

    def union(a, b):
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[rb] = ra

    runs = []          # (row, x0, x1, run_id)
    prev = []          # 上一行的 runs
    for y in range(h):
        row = mask[y]
        if not row.any():
            prev = []
            continue
        xs = np.flatnonzero(row)
        # 拆成连续段
        breaks = np.flatnonzero(np.diff(xs) > 1)
        starts = np.concatenate(([0], breaks + 1))
        ends = np.concatenate((breaks, [len(xs) - 1]))
        cur = []
        for s, e in zip(starts, ends):
            x0, x1 = int(xs[s]), int(xs[e])
            rid = len(parent)
            parent.append(rid)
            runs.append([rid, y, x0, x1])
            cur.append((x0, x1, rid))
        # 与上一行有交叠的 run 合并
        for x0, x1, rid in cur:
            for px0, px1, pid in prev:
                if x1 >= px0 and px1 >= x0:
                    union(rid, pid)
        prev = cur

    groups = {}
    for rid, y, x0, x1 in runs:
        r = find(rid)
        g = groups.get(r)
        if g is None:
            groups[r] = [x0, y, x1, y, x1 - x0 + 1]
        else:
            g[0] = min(g[0], x0)
            g[1] = min(g[1], y)
            g[2] = max(g[2], x1)
            g[3] = max(g[3], y)
            g[4] += x1 - x0 + 1
    return [((g[0], g[1], g[2], g[3]), g[4], g[2]) for g in groups.values()]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--dirname", default=ANIM)
    ap.add_argument("--apply", action="store_true")
    ap.add_argument("--max-size", type=int, default=80)
    ap.add_argument("--max-height", type=int, default=60)
    args = ap.parse_args()

    files = sorted(f for f in os.listdir(args.dirname) if f.lower().endswith(".png"))
    backup = os.path.join(args.dirname, "_corner_backup")
    hits = 0
    touched = 0
    for fn in files:
        path = os.path.join(args.dirname, fn)
        im = Image.open(path).convert("RGBA")
        alpha = np.array(im)[:, :, 3]
        comps = label_strip(alpha, STRIP)
        bad = []
        for bbox, area, maxx in comps:
            bw = bbox[2] - bbox[0] + 1
            bh = bbox[3] - bbox[1] + 1
            # 判定（三条同时满足）：
            #   1. 完全没接到右侧 → 与身体不相连
            #   2. 紧贴左边缘（x0 <= 8）→ 就是 BBCF 那块贴在 x=0 的口型部件
            #   3. 又小又扁（宽<=80、高<=60）→ 排除刀光/特效那类长条
            fill = area / float(bw * bh)   # 填充率：细长的刀光/发丝线填充率很低
            if (maxx < STRIP - 1 and bbox[0] <= 8
                    and bw <= args.max_size and bh <= args.max_height
                    and area >= 60 and fill >= 0.5):
                bad.append((bbox, area))
        if not bad:
            continue
        hits += 1
        print(f"{fn}: 碎块 {[(b[0], b[1]) for b in bad]}")
        if args.apply:
            os.makedirs(backup, exist_ok=True)
            shutil.copy2(path, os.path.join(backup, fn))
            arr = np.array(im)
            for bbox, _ in bad:
                x0, y0, x1, y1 = bbox
                arr[y0:y1 + 1, x0:x1 + 1, 3] = 0
            Image.fromarray(arr, "RGBA").save(path)
            touched += 1

    print(f"\n有碎块的帧: {hits} 张{('，已处理 ' + str(touched) + ' 张') if args.apply else '（仅报告，加 --apply 才写回）'}")


main()
