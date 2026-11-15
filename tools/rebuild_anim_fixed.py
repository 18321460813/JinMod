#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用修好的解包器重建 mod 里的动画帧，**沿用旧帧的几何参数**（缩放/位移/翻转），
这样人物的位置和大小与旧帧完全一致，只是帧内的错误像素被修正。

做法：
  1. 从游戏 pac 里用新解码器解出源帧
  2. 对每个动作，拿旧帧（备份）反推当时的几何参数 (S, tx, ty, flip)
     —— 用「最大连通块质心对齐 + IoU 打分」在小范围内搜索，拟合质量可验证
  3. 用**同一组参数**渲染新源帧 → 人物位置不变，帧内错位被修正

用法：
  python rebuild_anim_fixed.py --out <输出目录> [--only anim1,anim2] [--apply]
  默认只写临时目录并打印报告；加 --apply 才覆盖 JinMod/images/charui/anim
"""
import argparse
import json
import os
import struct
import sys
from collections import deque

from PIL import Image

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
ANIM = r"C:\dev\JinMod\JinMod\images\charui\anim"
OLD = r"C:\dev\JinMod\art_src\backup_anim_before_redecode"

# anims.json 里没有 sources 的老动作（来源见各 make_*_frames.py 的注释）
LEGACY = {
    "idle": [("jn000", 0, 10)],
    "glove": [("jn001", 0, 10)],
    "guard": [("jn040", 0, 6)],
    "crouch": [("jn043", 0, 6)],
    "hit": [("jn050", 0, 6)],
    "victory": [("jn610", 0, 9)],
    "death": [("jn620", 0, 9)],
    "attack": [("jn200", 0, 6)],
    "overload": [("jn333", 0, 11)],
}


def load_jin():
    pals = iter_hpl(os.path.join(GAME, "char_jn_pal.pac"))
    ext = pals["jn00_00.hpl"]
    blobs = unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())
    cache = {}
    for name, blob in iter_fpac(blobs):
        cache[name[:-4]] = blob
    return cache, ext


def decode_png(blob, ext):
    return hip_to_png(blob, ext)                      # 默认 = 新（正确）解码


def biggest_centroid(mask):
    """最大连通块的质心（用 1/2 采样加速）。"""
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


def iou(a, b):
    """两张同尺寸 mask 的 IoU（1/2 采样）。"""
    pa, pb = a.load(), b.load()
    w, h = a.size
    inter = union = 0
    for y in range(0, h, 2):
        for x in range(0, w, 2):
            fa = pa[x, y] > 0
            fb = pb[x, y] > 0
            if fa or fb:
                union += 1
                if fa and fb:
                    inter += 1
    return inter / union if union else 0.0


def render(src, scale, tx, ty, flip, size, resample=Image.LANCZOS):
    canvas = Image.new("RGBA", size, (0, 0, 0, 0))
    sw = max(1, int(round(src.width * scale)))
    sh = max(1, int(round(src.height * scale)))
    im = src.resize((sw, sh), resample)
    if flip:
        im = im.transpose(Image.FLIP_LEFT_RIGHT)
    canvas.alpha_composite(im, (int(round(tx)), int(round(ty))))
    return canvas


def fit(src, old):
    """找 (scale, tx, ty, flip) 使 src 渲染后最像 old。"""
    a = src.split()[3].point(lambda v: 255 if v > 0 else 0)
    b = old.split()[3].point(lambda v: 255 if v > 0 else 0)
    cb = biggest_centroid(b)
    if cb is None:
        return None
    best = None
    ab, bb = a.getbbox(), b.getbbox()
    if not ab or not bb:
        return None
    s0 = (bb[3] - bb[1]) / max(1, (ab[3] - ab[1]))
    for flip in (False, True):
        src2 = src.transpose(Image.FLIP_LEFT_RIGHT) if flip else src
        a2 = a.transpose(Image.FLIP_LEFT_RIGHT) if flip else a
        for k in range(-40, 41):
            scale = s0 * (1 + k * 0.0025)
            sw = max(1, int(round(src2.width * scale)))
            sh = max(1, int(round(src2.height * scale)))
            scaled_mask = a2.resize((sw, sh), Image.NEAREST)
            ca = biggest_centroid(scaled_mask)
            if ca is None:
                continue
            tx = cb[1] - ca[1]
            ty = cb[2] - ca[2]
            out = render(src2, scale, tx, ty, False, old.size)
            score = iou(out.split()[3].point(lambda v: 255 if v > 0 else 0), b)
            if best is None or score > best[0]:
                best = (score, scale, tx, ty, flip)
    return best


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", required=True)
    ap.add_argument("--only", default="")
    ap.add_argument("--apply", action="store_true")
    ap.add_argument("--fit-frame", type=int, default=0)
    args = ap.parse_args()

    meta = json.load(open(os.path.join(ANIM, "anims.json"), encoding="utf-8"))
    cache, ext = load_jin()

    # 收集每个动作的源帧表
    plan = {}
    for anim, spec in meta["anims"].items():
        src_entries = []
        for s in spec.get("sources", []):
            code = s.split("/")[-1].strip().split()[0]
            import re
            m = re.search(r"从第\s*(\d+)\s*帧起\s*(\d+)", s)
            if not m or code == "@num":
                src_entries = []
                break
            src_entries.append((code, int(m.group(1)), int(m.group(2))))
        if not src_entries and anim in LEGACY:
            src_entries = LEGACY[anim]
        if not src_entries:
            continue
        plan[anim] = src_entries

    only = [x.strip() for x in args.only.split(",") if x.strip()]
    if only:
        plan = {k: v for k, v in plan.items() if k in only}

    os.makedirs(args.out, exist_ok=True)
    report = []
    for anim, entries in sorted(plan.items()):
        frames = []
        for code, start, count in entries:
            for i in range(start, start + count):
                key = f"{code}_{i:02d}"
                if key not in cache:
                    continue
                frames.append((key, decode_png(cache[key], ext)))

        old_files = sorted(f for f in os.listdir(OLD) if f.startswith(anim + "_") and f.endswith(".png"))
        if not old_files or not frames:
            report.append((anim, 0, 0.0, 0, 0, "跳过（无旧帧或源帧）"))
            continue

        fit_i = min(args.fit_frame, len(frames) - 1, len(old_files) - 1)
        old_ref = Image.open(os.path.join(OLD, old_files[fit_i])).convert("RGBA")
        params = fit(frames[fit_i][1], old_ref)
        if params is None:
            report.append((anim, len(frames), 0.0, 0, 0, "拟合失败"))
            continue

        score, scale, tx, ty, flip = params
        dxs = []
        wrote = 0
        for idx, (key, img) in enumerate(frames):
            if idx >= len(old_files):
                break
            out = render(img, scale, tx, ty, flip, old_ref.size)
            out.save(os.path.join(args.out, f"{anim}_{idx:02d}.png"))
            wrote += 1
            old = Image.open(os.path.join(OLD, old_files[idx])).convert("RGBA")
            ca = biggest_centroid(out.split()[3].point(lambda v: 255 if v > 0 else 0))
            cb = biggest_centroid(old.split()[3].point(lambda v: 255 if v > 0 else 0))
            if ca and cb:
                dxs.append(ca[1] - cb[1])
        med = sorted(dxs)[len(dxs) // 2] if dxs else 0
        worst = max((abs(d) for d in dxs), default=0)
        report.append((anim, wrote, score, med, worst, f"scale={scale:.4f} flip={flip}"))

    print(f"{'动作':16s} {'帧数':>4s} {'拟合IoU':>7s} {'中位dx':>7s} {'最大|dx|':>8s}  参数")
    for anim, n, score, med, worst, info in report:
        print(f"{anim:16s} {n:4d} {score:7.3f} {med:7.1f} {worst:8.1f}  {info}")

    if args.apply:
        for f in os.listdir(args.out):
            src = os.path.join(args.out, f)
            dst = os.path.join(ANIM, f)
            with open(src, "rb") as fh:
                data = fh.read()
            with open(dst, "wb") as fh:
                fh.write(data)
        print(f"已覆盖写入 {args.out} → {ANIM}")
    else:
        print(f"（仅写入 {args.out}，未覆盖）")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
