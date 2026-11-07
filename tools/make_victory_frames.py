#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成「胜利」动作帧（jn610）。

关键约束：
- 复用现有画布尺寸与缩放（从 anims.json 读取），保证其它动作的偏移参数不受影响
- 只写 victory_*.png，不碰其它帧
- 脚掌对齐画布水平中心，逐帧钉住，不会左右晃
"""
import glob
import json
import os

from PIL import Image

SRC = r"C:\dev\JinMod\art_src\reference\jin\actions"
OUT = r"C:\dev\JinMod\JinMod\images\charui\anim"
PAD = 30



def clean(im, margin=25):
    """只保留与主体相邻的连通块，去掉离体碎片。"""
    from collections import deque
    w, h = im.size
    a = im.getchannel("A").load()
    seen = set()
    comps = []
    for y in range(h):
        for x in range(w):
            if (x, y) in seen or a[x, y] < 24:
                continue
            q = deque([(x, y)])
            seen.add((x, y))
            pts = []
            while q:
                cx, cy = q.popleft()
                pts.append((cx, cy))
                for nx, ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                    if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and a[nx, ny] >= 24:
                        seen.add((nx, ny))
                        q.append((nx, ny))
            comps.append(pts)
    if not comps:
        return im
    comps.sort(key=len, reverse=True)
    main = comps[0]
    xs = [q[0] for q in main]
    ys = [q[1] for q in main]
    bx0, bx1 = min(xs) - margin, max(xs) + margin
    by0, by1 = min(ys) - margin, max(ys) + margin
    keep = [q for c in comps
            if len(c) >= 60
            and bx0 <= sum(t[0] for t in c)/len(c) <= bx1
            and by0 <= sum(t[1] for t in c)/len(c) <= by1
            for q in c]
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


def sole(im):
    w, h = im.size
    a = im.getchannel("A").load()
    for y in range(h - 1, max(0, h - 40), -1):
        xs = [x for x in range(w) if a[x, y] > 24]
        if xs:
            return (min(xs) + max(xs)) / 2
    return None


def main() -> int:
    with open(os.path.join(OUT, "anims.json"), encoding="utf-8") as fh:
        meta = json.load(fh)

    scale = meta["scale"]
    canvas_w, canvas_h = meta["canvas"]
    print(f"复用画布 {canvas_w}x{canvas_h}，缩放 {scale}")

    files = sorted(glob.glob(os.path.join(SRC, "jn610_*.png")))
    if not files:
        print("找不到 jn610 帧")
        return 1

    target_sole = canvas_w / 2
    count = 0
    for i, p in enumerate(files):
        im = trim(clean(Image.open(p).convert("RGBA")))
        sw = int(round(im.width * scale))
        sh = int(round(im.height * scale))
        scaled = im.resize((sw, sh), Image.LANCZOS)
        s = sole(im)
        cs = None if s is None else s * scale

        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        x = int(round((target_sole - cs) - sw / 2)) if cs is not None else (canvas_w - sw) // 2
        y = canvas_h - PAD - sh
        canvas.alpha_composite(scaled, (x, y))

        # 二次校正：按画布上的实际脚掌位置做整数像素对齐
        cur = sole(canvas)
        if cur is not None:
            fix = int(round(target_sole - cur))
            if fix != 0:
                moved = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
                moved.alpha_composite(canvas, (fix, 0))
                canvas = moved

        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)   # 与其它动作保持一致（朝右）
        canvas.save(os.path.join(OUT, f"victory_{i:02d}.png"))
        count += 1
        print(f"  victory_{i:02d}.png 脚掌={sole(canvas)}")

    # 更新元数据（只加 victory，不动其它）
    meta.setdefault("anims", {})["victory"] = {"frames": count, "loop": False}
    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=1)

    # offsets.json 增加 victory 的占位（全 0，不影响其它）
    off_path = os.path.join(OUT, "offsets.json")
    if os.path.exists(off_path):
        with open(off_path, encoding="utf-8") as fh:
            offs = json.load(fh)
        offs["victory"] = [0.0] * count
        with open(off_path, "w", encoding="utf-8") as fh:
            json.dump(offs, fh, ensure_ascii=False, indent=1)

    print(f"完成：{count} 帧")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
