#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
卡图切图工具
------------
把任意尺寸的截图，居中等比裁切成 25:19，输出：
  - 大图 1000x760  -> JinMod/images/card_portraits/big/<name>.png
  - 小图 250x190   -> JinMod/images/card_portraits/<name>.png
  - 源文件(PSD)    -> art_src/<name>.psd  （单层，可在 PS 里继续加图层）

用法：
  1) 把截图丢进 art_src/inbox/ 然后双击 切图.cmd（逐个提示命名）
  2) 或者命令行：python 切图.py --input a.png --name mist_spear
"""

import argparse
import os
import shutil
import struct
import sys

from PIL import Image

BIG_W, BIG_H = 1000, 760
SMALL_W, SMALL_H = 250, 190
RATIO = BIG_W / BIG_H          # 25:19
EXTS = (".png", ".jpg", ".jpeg", ".bmp", ".webp", ".tif", ".tiff")

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BIG_DIR = os.path.join(ROOT, "JinMod", "images", "card_portraits", "big")
SMALL_DIR = os.path.join(ROOT, "JinMod", "images", "card_portraits")
ART_SRC = os.path.join(ROOT, "art_src")
INBOX = os.path.join(ART_SRC, "inbox")
DONE = os.path.join(INBOX, "_done")


def sanitize(name: str) -> str:
    """统一成卡牌文件名风格：小写、空格转下划线、只留字母数字下划线。"""
    name = os.path.splitext(os.path.basename(name))[0].strip().lower()
    out = []
    for ch in name:
        if ch.isalnum():
            out.append(ch)
        elif ch in " -_":
            out.append("_")
    return "".join(out).strip("_")


def center_crop_to_ratio(im: Image.Image, ratio: float, anchor: str = "center") -> Image.Image:
    """等比裁切到指定宽高比（不缩放）。"""
    w, h = im.size
    cur = w / h
    if abs(cur - ratio) < 1e-6:
        return im

    if cur > ratio:
        # 太宽 -> 裁左右
        new_w = int(round(h * ratio))
        new_h = h
    else:
        # 太高 -> 裁上下
        new_w = w
        new_h = int(round(w / ratio))

    if anchor == "top":
        top = 0
        left = (w - new_w) // 2
    elif anchor == "bottom":
        top = h - new_h
        left = (w - new_w) // 2
    elif anchor == "left":
        left = 0
        top = (h - new_h) // 2
    elif anchor == "right":
        left = w - new_w
        top = (h - new_h) // 2
    else:  # center
        left = (w - new_w) // 2
        top = (h - new_h) // 2

    return im.crop((left, top, left + new_w, top + new_h))


def write_flat_psd(path: str, im: Image.Image) -> None:
    """
    写一个最小可用的 PSD（单层、RGB、8 位、无压缩）。
    Photoshop 打开后是一张 Background 图层，可以继续叠加图层作画。
    """
    im = im.convert("RGB")
    w, h = im.size
    header = b"8BPS" + struct.pack(">H", 1) + b"\x00" * 6
    header += struct.pack(">HIIHH", 3, h, w, 8, 3)   # channels, height, width, depth, RGB
    body = struct.pack(">I", 0)      # color mode data
    body += struct.pack(">I", 0)     # image resources
    body += struct.pack(">I", 0)     # layer and mask info（空 = 单层平铺）
    body += struct.pack(">H", 0)     # compression = raw

    with open(path, "wb") as f:
        f.write(header)
        f.write(body)
        for ch in range(3):          # 平面顺序 R, G, B
            f.write(im.getchannel(ch).tobytes())


def process_one(src: str, name: str, anchor: str = "center", move_done: bool = True) -> dict:
    for d in (BIG_DIR, SMALL_DIR, ART_SRC, INBOX, DONE):
        os.makedirs(d, exist_ok=True)

    im = Image.open(src)
    orig_size = im.size
    im = im.convert("RGBA") if im.mode in ("P", "LA") else im
    cropped = center_crop_to_ratio(im, RATIO, anchor)

    big = cropped.resize((BIG_W, BIG_H), Image.LANCZOS)
    small = cropped.resize((SMALL_W, SMALL_H), Image.LANCZOS)

    big_path = os.path.join(BIG_DIR, name + ".png")
    small_path = os.path.join(SMALL_DIR, name + ".png")
    psd_path = os.path.join(ART_SRC, name + ".psd")

    big.save(big_path, "PNG", optimize=True)
    small.save(small_path, "PNG", optimize=True)
    write_flat_psd(psd_path, big)

    if move_done:
        os.makedirs(DONE, exist_ok=True)
        shutil.move(src, os.path.join(DONE, os.path.basename(src)))

    return {
        "name": name,
        "orig": orig_size,
        "cropped": cropped.size,
        "big": big_path,
        "small": small_path,
        "psd": psd_path,
    }


def interactive() -> int:
    os.makedirs(INBOX, exist_ok=True)
    files = [f for f in sorted(os.listdir(INBOX)) if f.lower().endswith(EXTS)]
    if not files:
        print("=" * 60)
        print(" art_src\\inbox\\ 里没有图片。")
        print(" 请把截图放进这个文件夹，然后重新双击 切图.cmd")
        print(" 路径: " + INBOX)
        print("=" * 60)
        return 1

    print("=" * 60)
    print(f" 找到 {len(files)} 张图片，开始处理（直接回车 = 用原文件名）")
    print(" 命名规则：小写字母/数字/下划线，例如 mist_spear")
    print("=" * 60)

    ok, fail = 0, 0
    for f in files:
        src = os.path.join(INBOX, f)
        default = sanitize(f)
        print("")
        print(f"[{f}]")
        try:
            name = input(f"  卡牌文件名（回车 = {default}）: ").strip()
        except EOFError:
            name = ""
        name = sanitize(name) or default
        if not name:
            print("  ✗ 名字无效，跳过")
            fail += 1
            continue
        try:
            r = process_one(src, name)
            print(f"  ✓ 原图 {r['orig'][0]}x{r['orig'][1]} → 裁切 {r['cropped'][0]}x{r['cropped'][1]}")
            print(f"    大图 {BIG_W}x{BIG_H}  → images\\card_portraits\\big\\{name}.png")
            print(f"    小图 {SMALL_W}x{SMALL_H}  → images\\card_portraits\\{name}.png")
            print(f"    源文件        → art_src\\{name}.psd")
            ok += 1
        except Exception as e:
            print(f"  ✗ 失败: {e}")
            fail += 1

    print("")
    print("=" * 60)
    print(f" 完成：成功 {ok} 张，失败 {fail} 张")
    print(" 下一步：双击 build.cmd 编译并部署，然后进游戏验证")
    print("=" * 60)
    return 0 if fail == 0 else 2


def main() -> int:
    ap = argparse.ArgumentParser(description="卡图切图工具：任意尺寸 → 25:19 卡图")
    ap.add_argument("--input", help="输入图片路径")
    ap.add_argument("--name", help="卡牌文件名（小写英文）")
    ap.add_argument("--anchor", default="center",
                    choices=["center", "top", "bottom", "left", "right"],
                    help="裁切锚点，默认居中")
    ap.add_argument("--keep", action="store_true", help="不移动原图")
    args = ap.parse_args()

    if args.input:
        if not args.name:
            print("缺少 --name")
            return 1
        r = process_one(args.input, sanitize(args.name), args.anchor, move_done=not args.keep)
        print(f"✓ {r['orig'][0]}x{r['orig'][1]} → {r['big']}")
        print(f"                             {r['small']}")
        print(f"                             {r['psd']}")
        return 0

    return interactive()


if __name__ == "__main__":
    sys.exit(main())
