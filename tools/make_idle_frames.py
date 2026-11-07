#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""琴恩战斗动画帧生成（v8 极简版）

原则：不猜测、不检测，只做确定的排版，保证「不裁切、不意外偏移」。
- 每帧裁到内容后按「水平居中 + 底边固定」摆放
- 画布尺寸 = 最大帧 + 统一边距
- 所有帧统一缩放

位置微调交给运行时的 visuals.json（AnimOffsets / FrameOffsets）。
"""
import glob
import json
import os

from PIL import Image

SRC = r"C:\dev\JinMod\art_src\reference\jin\actions"
OUT = r"C:\dev\JinMod\JinMod\images\charui\anim"
TARGET_HEIGHT = 620
MARGIN = 24

ANIMS = [
    ("jn000", "idle", True),
    ("jn001", "glove", False),
    ("jn040", "guard", False),
    ("jn043", "crouch", False),
    ("jn050", "hit", False),
]



def clean(im, margin=20):
    from collections import deque
    w, h = im.size
    a = im.getchannel("A").load()
    seen = set()
    comps = []
    for y0 in range(h):
        for x0 in range(w):
            if (x0, y0) in seen or a[x0, y0] < 24:
                continue
            q = deque([(x0, y0)])
            seen.add((x0, y0))
            pts = []
            while q:
                x, y = q.popleft()
                pts.append((x, y))
                for nx, ny in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
                    if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and a[nx, ny] >= 24:
                        seen.add((nx, ny))
                        q.append((nx, ny))
            comps.append(pts)
    if not comps:
        return im
    comps.sort(key=len, reverse=True)
    main = comps[0]
    xs = [p[0] for p in main]
    ys = [p[1] for p in main]
    bx0, bx1 = min(xs) - margin, max(xs) + margin
    by0, by1 = min(ys) - margin, max(ys) + margin
    keep = [p for c in comps
            if bx0 <= sum(q[0] for q in c)/len(c) <= bx1
            and by0 <= sum(q[1] for q in c)/len(c) <= by1
            for p in c]
    mask = Image.new("L", im.size, 0)
    mp = mask.load()
    for x, y in keep:
        mp[x, y] = 255
    out = im.copy()
    out.putalpha(mask)
    return out


def trim(im):
    bb = im.getchannel("A").getbbox()
    return im.crop(bb) if bb else im


def main() -> int:
    os.makedirs(OUT, exist_ok=True)
    for f in glob.glob(os.path.join(OUT, "*.png")):
        os.remove(f)

    data = []
    for prefix, tag, loop in ANIMS:
        files = sorted(glob.glob(os.path.join(SRC, prefix + "_*.png")))
        if not files:
            print(f"跳过 {tag}")
            continue
        imgs = [trim(clean(Image.open(p).convert("RGBA"))) for p in files]
        data.append((tag, loop, imgs))

    if not data:
        print("没有可用帧")
        return 1

    idle = next(imgs for tag, _, imgs in data if tag == "idle")
    body_h = max(im.height for im in idle)
    scale = TARGET_HEIGHT / body_h

    max_w = max(im.width for _, _, imgs in data for im in imgs)
    max_h = max(im.height for _, _, imgs in data for im in imgs)
    canvas_w = int(round(max_w * scale)) + MARGIN * 2
    canvas_h = int(round(max_h * scale)) + MARGIN * 2

    meta = {}
    for tag, loop, imgs in data:
        for i, im in enumerate(imgs):
            sw = int(round(im.width * scale))
            sh = int(round(im.height * scale))
            scaled = im.resize((sw, sh), Image.LANCZOS)
            canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
            x = (canvas_w - sw) // 2
            y = canvas_h - MARGIN - sh
            canvas.alpha_composite(scaled, (x, y))
            canvas.save(os.path.join(OUT, f"{tag}_{i:02d}.png"))
        meta[tag] = {"frames": len(imgs), "loop": loop}
        print(f"{tag}: {len(imgs)} 帧")

    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8") as fh:
        json.dump({"scale": round(scale, 4), "canvas": [canvas_w, canvas_h], "anims": meta},
                  fh, ensure_ascii=False, indent=1)

    print(f"完成：画布 {canvas_w}x{canvas_h}，缩放 {scale:.3f}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
