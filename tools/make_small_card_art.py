#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从大卡图生成小卡图。

用法：
  python tools\make_small_card_art.py damage_correction
  python tools\make_small_card_art.py --all        # 所有缺小图的大图
  python tools\make_small_card_art.py --all --force

尺寸规则：
  普通卡  大 1000x760  ->  小 250x190   (25:19)
  先古卡  大 606x852   ->  小 250x350   (0.71)
  比例按大图自动判断，缩放时等比拉伸到目标尺寸（大图比例本身就对，不会变形）。
"""
import argparse
import os

from PIL import Image

BIG = r"C:\dev\JinMod\JinMod\images\card_portraits\big"
SMALL = r"C:\dev\JinMod\JinMod\images\card_portraits"

# 目标尺寸：按大图宽高比选最近的一档
TARGETS = [
    (250, 190, 1000 / 760, "普通卡"),
    (250, 350, 606 / 852, "先古卡"),
]


def pick_target(w, h):
    ratio = w / h
    return min(TARGETS, key=lambda t: abs(t[2] - ratio))


def convert(name, force=False):
    src = os.path.join(BIG, name + ".png")
    dst = os.path.join(SMALL, name + ".png")
    if not os.path.exists(src):
        print(f"  跳过（没有大图）: {name}")
        return False
    if os.path.exists(dst) and not force:
        print(f"  跳过（小图已存在）: {name}  → 加 --force 覆盖")
        return False

    im = Image.open(src).convert("RGBA")
    tw, th, _, kind = pick_target(im.width, im.height)
    im2 = im.resize((tw, th), Image.LANCZOS)
    im2.save(dst, "PNG")
    print(f"  {name}: {im.size} ({kind}) → {im2.size}   {os.path.getsize(dst)/1024:.0f} KB")
    return True


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("names", nargs="*", help="卡图文件名（不含 .png）")
    ap.add_argument("--all", action="store_true", help="处理 big 里所有图")
    ap.add_argument("--force", action="store_true", help="覆盖已存在的小图")
    args = ap.parse_args()

    if args.all:
        names = sorted(f[:-4] for f in os.listdir(BIG) if f.lower().endswith(".png"))
    else:
        names = args.names

    if not names:
        print("用法: python tools\\make_small_card_art.py <名字> [--force] 或 --all")
        return 1

    print(f"处理 {len(names)} 张")
    done = sum(1 for n in names if convert(n, args.force))
    print(f"完成：生成 {done} 张")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
