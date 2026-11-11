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

对齐规则：脚掌中心对齐画布中心、底边对齐地面线（768-30+extra_top）、最后整帧水平镜像。

**底边不是无限往下认**。剑尖扎进地面、冰刃拖到脚下时，内容底边会远远低于脚底；
如果直接拿「内容最底边」贴地面，就会把整个人顶到空中
（超载版第 33~37、39 帧原本就是这么飘起来的，脚离地 124px）。
现在竖直对齐取 min(内容底边, 脚底 + FOOT_TOL)：
  - 脚是实心的一坨，foot_row() 从下往上找第一条「够宽的横条」，细长的剑身/冰刃会被跳过；
  - 只允许内容底边比脚底低 FOOT_TOL（源图像素）以内，超出的部分不参与对齐。
正常情况下（脚踩地、内容底边≈鞋底轮廓）这条规则和以前完全一样，输出逐字节不变；
只有「剑插进地里」那几帧才会改成按脚底对齐，脚落回地面，剑尖留在画布底部。
画布会自动加高，把伸到地面线以下的剑尖装进去，不会被切掉。

配套注意：画布加高后 visual.json 里 AnimOffsets.<anim>.Y 不要再写一遍 -extra_top，
anims.json 的 y_offset 已经负责竖直对齐，两个都写会变成双倍位移。
"""
import glob
import json
import math
import os
import re

from PIL import Image

PKG = r"D:\JinMod\JinMod-素材-v0.1.0\anim"
OUT = r"D:\JinMod\JinMod\JinMod\images\charui\anim"
PAD = 30

# 地面线以下再留这么多像素，别让剑尖贴着画布边缘
BOTTOM_MARGIN = 20
# 成品画布上「算作脚/膝」的最小横条宽度（像素）；剑身/冰刃只有 11~13 宽
FOOT_MINW = 14
# 内容底边最多允许比脚底低这么多（源图像素）；超出的部分不参与竖直对齐。
# 实测正常帧只低 1~2 像素（鞋底那道深色轮廓），所以取 2：
# 正常帧的取整结果和旧版完全一致，只有「剑扎进地里」那几帧（低 79~80）会改按脚底对齐。
FOOT_TOL = 2

SRC_IF = os.path.join(PKG, "冻牙冰刃")      # jn430 1~27 帧
SRC_OD = os.path.join(PKG, "冻牙冰刃OD")    # jn330 超载版
SRC_VS = os.path.join(PKG, "虚空刃雪风")     # jn432 1~8 帧，未触发当身
SRC_VS_S = os.path.join(PKG, "虚空刃雪风当身")  # jn433 1~37 帧，触发当身

# 虚空刃雪风的当身版拆成三段，三段必须用同一个 extra_top，地面线才会对齐：
#   parry  jn432 00~02  摆好当身架势后停住，等敌人出手（取普通版前 3 帧）
#   dash   jn433 00~23  压低冲刺 + 横向飞身斩（前 2 帧原本是架势，现在并进冲刺）
#   end    jn433 24~36  收招
VS_TOP = 128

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
    {
        # 未触发当身：整段 8 帧，高度没超基准画布，不用加高
        "anim": "void_snowstorm",
        "extra_top": 0,
        "fps": 16.0,
        "sources": [(SRC_VS, "jn432", 0, 8)],
    },
    {
        "anim": "void_snowstorm_parry",
        "extra_top": VS_TOP,
        "fps": 12.0,
        "sources": [(SRC_VS, "jn432", 0, 3)],
    },
    {
        "anim": "void_snowstorm_dash",
        "extra_top": VS_TOP,
        "fps": 18.0,
        "sources": [(SRC_VS_S, "jn433", 0, 24)],
    },
    {
        "anim": "void_snowstorm_end",
        "extra_top": VS_TOP,
        "fps": 20.0,
        "sources": [(SRC_VS_S, "jn433", 24, 13)],
    },
]


def foot_row(im, minw):
    """从内容底边往上，第一条「横向连续 >= minw 个不透明像素」的行（y）。

    脚/膝是实心的一坨，宽度够；剑身、冰刃把脚底以下的区域拉长，但很细，会被跳过。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    a = im.getchannel("A").load()
    for y in range(bb[3] - 1, bb[1] - 1, -1):
        run = 0
        for x in range(im.width):
            if a[x, y] > 128:
                run += 1
                if run >= minw:
                    return y
            else:
                run = 0
    return None


def sole(im, minw, tol):
    """(脚掌中心 x, 竖直对齐用的底边 y)。

    x 仍取「内容底部 40 行」里最低的那一行（与旧版一致，横向不动）；
    y 取 min(内容底边, 脚底 + tol)：鞋底轮廓照旧算，伸到脚下的剑尖/冰刃不算。
    """
    bb = im.getchannel("A").getbbox()
    if not bb:
        return None
    a = im.getchannel("A").load()
    fy = foot_row(im, minw)
    bottom = bb[3] if fy is None else min(bb[3], fy + tol)
    for y in range(bb[3] - 1, max(bb[1], bb[3] - 40), -1):
        xs = [x for x in range(im.width) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2, bottom
    return None


def collect(sources):
    files = []
    for spec in sources:
        # (目录, 前缀, 取几张) 或 (目录, 前缀, 从第几帧开始, 取几张)
        if len(spec) == 4:
            src, prefix, start, count = spec
        else:
            src, prefix, count = spec
            start = 0
        # 跳过 jn330_15z 这类同帧的附加图层（只有特效、没有角色）
        found = [p for p in sorted(glob.glob(os.path.join(src, f"{prefix}_*.png")))
                 if not os.path.basename(p)[:-4].endswith("z")]
        files.extend(found[start:start + count])
    return files


def build(meta, spec):
    anim = spec["anim"]
    extra = spec["extra_top"]
    scale = meta["scale"]
    canvas_w = meta["canvas"][0]
    base_h = meta["canvas"][1] + extra
    target_x = canvas_w / 2
    ground = meta["canvas"][1] - PAD + extra

    files = collect(spec["sources"])
    if not files:
        print(f"  [{anim}] 找不到源帧，跳过")
        return 0

    minw_src = max(8, int(round(FOOT_MINW / scale)))
    tol_src = FOOT_TOL
    tol_out = int(round(FOOT_TOL * scale))

    # 第一遍：量「对齐底边以下还剩多少内容」（剑尖/冰刃），决定画布要加多高
    overhang = 0.0
    for p in files:
        img = Image.open(p).convert("RGBA")
        bb = img.getchannel("A").getbbox()
        s = sole(img, minw_src, tol_src)
        if bb and s is not None and bb[3] > s[1]:
            overhang = max(overhang, (bb[3] - s[1]) * scale)
    canvas_h = int(math.ceil(max(base_h, ground + overhang + BOTTOM_MARGIN)))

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

        s = sole(img, minw_src, tol_src)
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        if s is None:
            x = (canvas_w - sw) // 2
            y = ground - sh
        else:
            x = int(round(target_x - s[0] * scale))
            y = int(round(ground - s[1] * scale))
        canvas.alpha_composite(scaled, (x, y))

        cur = sole(canvas, FOOT_MINW, tol_out)
        if cur is not None:
            dx = int(round(target_x - cur[0]))
            dy = int(round(ground - cur[1]))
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
        "ground": ground,
        "sources": [("{} / {} 从第 {} 帧起 {}".format(os.path.basename(s[0]), s[1],
                                                   s[2] if len(s) == 4 else 0,
                                                   s[3] if len(s) == 4 else s[2])) for s in spec["sources"]],
    }
    print(f"  [{anim}] {len(files)} 帧，画布 {canvas_w}x{canvas_h}"
          f"（地面线 y={ground}，脚下预留 {canvas_h - ground}px，最长剑尖超出 {overhang:.0f}px），"
          f"上沿最小 {highest}，Y 应写 {-extra}")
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
