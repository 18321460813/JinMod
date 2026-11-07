#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""琴恩战斗动画帧生成（v9）

流程：
1. 清理碎块、裁掉透明边
2. 用「脚掌中心」做横向锚点：
   - idle / glove：逐帧对齐（消除漂移）
   - guard / crouch / hit：整段用首帧的修正量（保留动作原生位移）
3. 渲染到统一画布（底边固定 + 边距）
4. 在最终画布上再量一次脚掌，做整数像素修正
5. 打印每帧最终脚掌位置，便于验证
"""
import glob
import json
import os
from collections import deque

from PIL import Image

SRC = r"C:\dev\JinMod\art_src\reference\jin\actions"
OUT = r"C:\dev\JinMod\JinMod\images\charui\anim"
TARGET_HEIGHT = 620
MARGIN = 0

ANIMS = [
    ("jn000", "idle", True),
    ("jn001", "glove", False),
    ("jn040", "guard", False),
    ("jn043", "crouch", False),
    ("jn050", "hit", False),
]

LOOPING = {"idle", "glove"}


def clean(im, margin=20):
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
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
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
            if bx0 <= sum(q[0] for q in c) / len(c) <= bx1
            and by0 <= sum(q[1] for q in c) / len(c) <= by1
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


def sole_center(im):
    """底部 40 行内像素的横向范围中点。"""
    w, h = im.size
    a = im.getchannel("A").load()
    for y in range(h - 1, max(0, h - 40), -1):
        xs = [x for x in range(w) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2
    return None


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
        return 1

    idle = next(imgs for tag, _, imgs in data if tag == "idle")
    scale = TARGET_HEIGHT / max(im.height for im in idle)

    ref_sole = sole_center(idle[0])
    max_h = max(im.height for _, _, imgs in data for im in imgs)
    # 宽度要覆盖「每帧缩放宽 + 横向修正量」的最坏情况
    worst_w = 0.0
    for tag, _, imgs in data:
        for im in imgs:
            s = sole_center(im)
            dx = 0.0 if s is None else abs(ref_sole - s)
            worst_w = max(worst_w, im.width * scale + dx * scale * 2)
    PAD = 30
    canvas_w = int(round(worst_w)) + PAD * 2
    canvas_h = int(round(max_h * scale)) + PAD * 2


    group_dx = {}
    final = []
    for tag, loop, imgs in data:
        entries = []
        if tag in LOOPING:
            for im in imgs:
                s = sole_center(im)
                dx = 0.0 if s is None else (ref_sole - s)
                entries.append((im, dx))
        else:
            s = sole_center(imgs[0])
            dx0 = 0.0 if s is None else (ref_sole - s)
            group_dx[tag] = dx0
            entries.extend((im, dx0) for im in imgs)
        final.append((tag, loop, entries))

    # 先在画布上渲染 idle 首帧，确定"屏幕坐标"下的基准脚掌位置
    def render(im, dx):
        sw = int(round(im.width * scale))
        sh = int(round(im.height * scale))
        scaled = im.resize((sw, sh), Image.LANCZOS)
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        x = int(round((canvas_w - sw) / 2 + dx * scale))
        y = canvas_h - sh
        canvas.alpha_composite(scaled, (x, y))
        return canvas

    def canvas_sole(canvas):
        w_c, h_c = canvas.size
        acc = canvas.getchannel("A").load()
        for yy in range(h_c - 1, max(0, h_c - 40), -1):
            xs = [xx for xx in range(w_c) if acc[xx, yy] > 24]
            if xs:
                return (min(xs) + max(xs)) / 2
        return None

    first_tag, first_loop, first_entries = final[0]
    # 让所有帧的脚掌都落在画布水平中心，这样精灵中心 = 角色位置
    ref_sole_screen = canvas_w / 2
    print(f"基准脚掌（画布坐标）: {ref_sole_screen}")

    meta = {}
    report = {}
    for tag, loop, entries in final:
        soled = []
        for i, (im, dx) in enumerate(entries):
            sw = int(round(im.width * scale))
            sh = int(round(im.height * scale))
            scaled = im.resize((sw, sh), Image.LANCZOS)
            canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
            x = int(round((canvas_w - sw) / 2 + dx * scale))
            y = canvas_h - PAD - sh
            canvas.alpha_composite(scaled, (x, y))

            # 画布上二次校正
            cur = None
            w_c, h_c = canvas.size
            acc = canvas.getchannel("A").load()
            for yy in range(h_c - 1, max(0, h_c - 40), -1):
                xs = [xx for xx in range(w_c) if acc[xx, yy] > 24]
                if xs:
                    cur = (min(xs) + max(xs)) / 2
                    break
            if cur is not None:
                fix = int(round(ref_sole_screen - cur))
                if fix != 0:
                    moved = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
                    moved.alpha_composite(canvas, (fix, 0))
                    canvas = moved
                    cur += fix

            canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
            canvas.save(os.path.join(OUT, f"{tag}_{i:02d}.png"))
            soled.append(None if cur is None else round(cur, 1))

        meta[tag] = {"frames": len(entries), "loop": loop}
        report[tag] = soled
        swing = None if None in soled else max(soled) - min(soled)
        print(f"{tag}: 脚掌 {soled}  摆幅 {swing}")

    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8") as fh:
        json.dump({"scale": round(scale, 4), "canvas": [canvas_w, canvas_h], "anims": meta,
                   "sole": report}, fh, ensure_ascii=False, indent=1)

    print(f"完成：画布 {canvas_w}x{canvas_h}，缩放 {scale:.3f}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
