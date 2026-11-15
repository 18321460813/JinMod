#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成「须佐形态」白面残影的动画帧（BBCF 白面 ha450 全套）。

和 make_overload_frames.py 同一套对齐逻辑：
  · 用 BBCF 每帧自带的 (xoff, yoff)（HIP 头 DATA[9]/DATA[10]）摆放，不做检测
  · 脚底压在画布底部 PAD 之上
  · 最后整体水平翻转（和琴恩其它帧一样是「烘焙朝左」，运行时用 FlipH 翻面）

尺寸：以琴恩「overload」动作的最高帧为基准，白面整体放大约 1.15 倍。
画布比琴恩高（1200 vs 768），代码里按 anims.json 的 canvas 把脚底对齐。

水平位置：**两遍** —— 第一遍先摆好并落盘，量出「躯干中心」和琴恩那套的差距，
第二遍按差值平移，保证两人身体叠在同一个位置（而不是并排站着）。

输出：JinMod/images/charui/anim/susanoo_XX.png + 更新 anims.json
"""
import json
import os
import statistics
import struct
import sys

from PIL import Image

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
OUT = r"C:\dev\JinMod\JinMod\images\charui\anim"
PREFIX = "ha450"
ANIM = "susanoo"
JIN_ANIM = "overload"
PALETTE = "ha00_00"
PAD = 30
CANVAS_W = 1333
CANVAS_H = 1200
SCALE_RATIO = 1.15          # 相对琴恩「超载」动作最高帧
FPS = 12.0

ANCHOR_LO, ANCHOR_HI = 0.40, 0.62      # 取躯干这一带来算「身体中心」


def torso_x(im: Image.Image):
    """身体中心：包围盒 40%~62% 高度这一带的不透明度加权横坐标。"""
    bb = im.getbbox()
    if not bb:
        return None
    x0, y0, x1, y1 = bb
    h = y1 - y0
    band = im.split()[3].crop((x0, y0 + int(h * ANCHOR_LO), x1, y0 + int(h * ANCHOR_HI)))
    px = band.load()
    total = weighted = 0.0
    for yy in range(band.height):
        for xx in range(band.width):
            v = px[xx, yy]
            if v:
                total += v
                weighted += v * (x0 + xx)
    return weighted / total if total else None


def median_anchor(path_fn, count: int):
    vals = []
    for i in range(count):
        p = path_fn(i)
        if not os.path.exists(p):
            break
        v = torso_x(Image.open(p).convert("RGBA"))
        if v is not None:
            vals.append(v)
    return statistics.median(vals) if vals else None


def main() -> int:
    with open(os.path.join(OUT, "anims.json"), encoding="utf-8") as fh:
        meta = json.load(fh)
    jin_scale = meta["scale"]

    # 1) 基准高度：琴恩 overload 动作里最高的那一帧
    jin_h = 0
    i = 0
    while True:
        p = os.path.join(OUT, f"{JIN_ANIM}_{i:02d}.png")
        if not os.path.exists(p):
            break
        bb = Image.open(p).getbbox()
        if bb:
            jin_h = max(jin_h, bb[3] - bb[1])
        i += 1
    jin_frames = i
    target_h = jin_h * SCALE_RATIO
    print(f"琴恩 {JIN_ANIM} 共 {jin_frames} 帧，最高 {jin_h}px → 白面目标高度 {target_h:.0f}px")

    # 2) 读白面 ha450 全套帧
    pals = iter_hpl(os.path.join(GAME, "char_ha_pal.pac"))
    ext = pals[PALETTE + ".hpl"]

    frames = []
    blobs = unwrap(open(os.path.join(GAME, "char_ha_img.pac"), "rb").read())
    for name, blob in iter_fpac(blobs):
        if not name.startswith(PREFIX + "_"):
            continue
        base = os.path.splitext(name)[0]
        if not base.split("_")[1].isdigit():
            continue                       # 跳过 _00z 之类的变体帧
        h2 = struct.unpack_from("<8I", blob, 32)
        frames.append((base, hip_to_png(blob, ext), h2[2], h2[3]))

    frames.sort(key=lambda t: t[0])
    if not frames:
        print("没找到帧")
        return 1
    print(f"取到 {len(frames)} 帧")

    # 3) 按目标高度算缩放
    min_y = min(yoff for _, _, _, yoff in frames)
    max_y = max(yoff + img.height for _, img, _, yoff in frames)
    src_h = max_y - min_y
    scale = target_h / src_h
    print(f"源内容高 {src_h}px → 缩放 {scale:.4f}")

    placed = []
    for name, img, xoff, yoff in frames:
        sw = max(1, int(round(img.width * scale)))
        sh = max(1, int(round(img.height * scale)))
        placed.append((img.resize((sw, sh), Image.LANCZOS),
                       int(round(xoff * scale)), int(round(yoff * scale))))

    content_w = max(px + im.width for im, px, _ in placed) - min(px for _, px, _ in placed)
    content_h = max(py + im.height for im, _, py in placed) - min(py for _, _, py in placed)
    tx = int(round((CANVAS_W - content_w) / 2 - min(px for _, px, _ in placed)))
    ty = int(round((CANVAS_H - PAD - content_h) - min(py for _, _, py in placed)))
    print(f"内容 {content_w}x{content_h}，位移 tx={tx} ty={ty}")

    def render(extra_x: int) -> None:
        for idx, (im, px, py) in enumerate(placed):
            canvas = Image.new("RGBA", (CANVAS_W, CANVAS_H), (0, 0, 0, 0))
            canvas.alpha_composite(im, (px + tx + extra_x, py + ty))
            canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
            canvas.save(os.path.join(OUT, f"{ANIM}_{idx:02d}.png"))

    # 4) 第一遍落盘 → 量身体中心差距 → 第二遍按差值平移
    render(0)
    jin_anchor = median_anchor(lambda k: os.path.join(OUT, f"{JIN_ANIM}_{k:02d}.png"), jin_frames)
    ha_anchor = median_anchor(lambda k: os.path.join(OUT, f"{ANIM}_{k:02d}.png"), len(placed))
    extra = 0
    if jin_anchor is not None and ha_anchor is not None:
        extra = int(round(ha_anchor - jin_anchor))   # 帧最后会整体翻转，所以画布上的修正方向要反过来
        print(f"身体中心：琴恩 {jin_anchor:.1f} / 白面 {ha_anchor:.1f} → 修正 {extra}")
    render(extra)

    # 5) 登记到 anims.json（帧数 / 画布；fps 由 visuals.json 的 SusanooGhost.Fps 决定）
    meta.setdefault("anims", {})[ANIM] = {
        "frames": len(placed),
        "loop": False,
        "fps": FPS,
        "canvas": [CANVAS_W, CANVAS_H],
        "scale": jin_scale,
        "sources": [f"须佐形态残影 / {PREFIX} 全套 {len(placed)} 帧，高度 ×{SCALE_RATIO}"],
    }
    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=1)

    print(f"完成：{len(placed)} 帧 → {ANIM}_00.png … {ANIM}_{len(placed) - 1:02d}.png")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
