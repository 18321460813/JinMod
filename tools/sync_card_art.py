#!/usr/bin/env python3
# -*- coding: utf-8 -*-
r"""同步卡图：大图有更新时，自动重新生成对应的小图。

规则：
  big\<名字>.png  →  card_portraits\<名字>.png
  - 小图不存在，或比大图旧 → 重新生成
  - 尺寸按大图比例自动判断：普通卡 250x190，先古卡 250x350
"""
import os

from PIL import Image

BIG = r"C:\dev\JinMod\JinMod\images\card_portraits\big"
SMALL = r"C:\dev\JinMod\JinMod\images\card_portraits"

TARGETS = [
    (250, 190, 1000 / 760, "普通卡"),
    (250, 350, 606 / 852, "先古卡"),
]


def pick_target(w, h):
    ratio = w / h
    return min(TARGETS, key=lambda t: abs(t[2] - ratio))


def main() -> int:
    if not os.path.isdir(BIG):
        print("找不到大图目录:", BIG)
        return 1

    names = sorted(f for f in os.listdir(BIG) if f.lower().endswith(".png"))
    print(f"大图 {len(names)} 张，检查中…\n")

    done = skipped = 0
    for f in names:
        src = os.path.join(BIG, f)
        dst = os.path.join(SMALL, f)
        name = f[:-4]

        need = not os.path.exists(dst) or os.path.getmtime(src) > os.path.getmtime(dst)
        if not need:
            skipped += 1
            continue

        im = Image.open(src).convert("RGBA")
        tw, th, _, kind = pick_target(im.width, im.height)
        im.resize((tw, th), Image.LANCZOS).save(dst, "PNG")
        reason = "新建" if not os.path.exists(dst) else "更新"
        print(f"  ✓ {name}  {im.size} ({kind}) → {tw}x{th}   [{reason}]")
        done += 1

    print(f"\n完成：生成 {done} 张，已是最新 {skipped} 张")
    if done:
        print("\n下一步：双击根目录的 build.cmd 编译部署")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
