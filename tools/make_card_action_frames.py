#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成「卡牌专属动作」帧。

源帧都在 JinMod-素材-v0.1.0\\anim\\<动作名>\\ 里（BBCF 原始帧，含特效），
输出到 JinMod\\JinMod\\images\\charui\\anim\\<anim>_XX.png。

在 ANIMS 里加一条就能做下一个动作：
  anim       输出用的帧前缀（= 代码里的动作名）
  extra_top  头顶额外留白（这个动作最高的那帧减去 738 就是下限）
  fps        只写进 anims.json 备查，真正播放帧率在 visuals.json
  sources    [(源目录, 源前缀, 取前几张), ...]，按顺序接起来

对齐规则与其它动作一致：脚掌中心对齐画布中心、内容底边对齐 768-30+extra_top、
最后整帧水平镜像。画布变高多少，visuals.json 里 AnimOffsets.<anim>.Y 就要写 -多少。
"""
import glob
import json
import os
import re

from PIL import Image

PKG = r"D:\JinMod\JinMod-素材-v0.1.0\anim"
OUT = r"D:\JinMod\JinMod\JinMod\images\charui\anim"
PAD = 30

SRC_IF = os.path.join(PKG, "冻牙冰刃")      # jn430 1~27 帧
SRC_OD = os.path.join(PKG, "冻牙冰刃OD")    # jn330 超载版

ANIMS = [
    {
        "anim": "ice_fang_blade",
        "extra_top": 320,
        "fps": 20.0,
        "sources": [(SRC_IF, "jn430", 27)],
    },
    {
        # 超载版 = 普通版前 25 帧 + 超载专用 27 帧
        "anim": "ice_fang_blade_od",
        "extra_top": 416,
        "fps": 20.0,
        "sources": [(SRC_IF, "jn430", 25), (SRC_OD, "jn330", 27)],
    },
]


def sole(im):
    """内容底部 40 行内的脚掌中心 x 与内容底边 y。"""
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    a = im.getchannel("A").load()
    for y in range(bb[3] - 1, max(bb[1], bb[3] - 40), -1):
        xs = [x for x in range(im.width) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2, bb[3]
    return None


def collect(sources):
    files = []
    for src, prefix, count in sources:
        # 跳过 jn330_15z 这类同帧的附加图层（只有特效、没有角色）
        found = [p for p in sorted(glob.glob(os.path.join(src, f"{prefix}_*.png")))
                 if not os.path.basename(p)[:-4].endswith("z")]
        files.extend(found[:count])
    return files


def build(meta, spec):
    anim = spec["anim"]
    extra = spec["extra_top"]
    scale = meta["scale"]
    canvas_w = meta["canvas"][0]
    canvas_h = meta["canvas"][1] + extra
    target_x = canvas_w / 2
    target_bottom = meta["canvas"][1] - PAD + extra

    files = collect(spec["sources"])
    if not files:
        print(f"  [{anim}] 找不到源帧，跳过")
        return 0

    for old in glob.glob(os.path.join(OUT, f"{anim}_*.png")):
        # 只删「<anim>_数字.png」，别误伤 ice_fang_blade_od_XX 这种同前缀的其它动作
        if re.fullmatch(rf"{re.escape(anim)}_\d+\.png", os.path.basename(old)):
            os.remove(old)

    highest = None
    for i, p in enumerate(files):
        img = Image.open(p).convert("RGBA")
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        scaled = img.resize((sw, sh), Image.LANCZOS)

        s = sole(img)
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        if s is None:
            x = (canvas_w - sw) // 2
            y = target_bottom - sh
        else:
            x = int(round(target_x - s[0] * scale))
            y = int(round(target_bottom - s[1] * scale))
        canvas.alpha_composite(scaled, (x, y))

        cur = sole(canvas)
        if cur is not None:
            dx = int(round(target_x - cur[0]))
            dy = int(round(target_bottom - cur[1]))
            if dx or dy:
                moved = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
                moved.alpha_composite(canvas, (dx, dy))
                canvas = moved

        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"{anim}_{i:02d}.png"))

        bb = canvas.getchannel("A").getbbox()
        if bb and (highest is None or bb[1] < highest):
            highest = bb[1]

    meta.setdefault("anims", {})[anim] = {
        "frames": len(files), "loop": False, "fps": spec["fps"],
        "canvas": [canvas_w, canvas_h], "y_offset": -extra,
        "sources": [f"{os.path.basename(src)}/{prefix} x{count}" for src, prefix, count in spec["sources"]],
    }
    print(f"  [{anim}] {len(files)} 帧，画布 {canvas_w}x{canvas_h}，上沿最小 {highest}"
          f"（{'没切到' if highest and highest > 0 else '贴边/切边'}），Y 应写 {-extra}")
    return len(files)


def main() -> int:
    with open(os.path.join(OUT, "anims.json"), encoding="utf-8") as fh:
        meta = json.load(fh)

    for spec in ANIMS:
        build(meta, spec)

    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8", newline="\n") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=1)
    print("anims.json 已更新")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
