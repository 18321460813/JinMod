#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从琴恩立绘裁出角色选择界面用的图标。

输出（覆盖 JinMod/images/charui/）：
  char_select_char_name.png          132x195  选人界面竖版头像
  char_select_char_name_locked.png   132x195  未解锁（灰度+压暗）
  character_icon_char_name.png       128x128  顶栏角色图标
  map_marker_char_name.png           128x128  地图标记
"""
import os

from PIL import Image, ImageEnhance

SRC = r"C:\Users\冯四友\Desktop\本本主义图片素材\jin-head.png"
OUT = r"C:\dev\JinMod\JinMod\images\charui"
PREVIEW = r"C:\dev\JinMod\art_src\reference\_icon_preview.png"

# 头部区域（相对源图 928x1271，可调）
HEAD_BOX = (272, 0, 700, 428)        # 头 + 肩，接近正方形（留出顶部余量）
PORTRAIT_BOX = (295, 0, 648, 521)    # 头 + 胸口，比例约 0.677


def remove_light_background(im: Image.Image, tol: int = 26) -> Image.Image:
    """把四角相连的浅色背景刷成透明（保留人物内部的浅色部分）。"""
    im = im.convert("RGBA")
    w, h = im.size
    px = im.load()

    # 已经是透明背景就别动
    corners = [px[0, 0], px[w - 1, 0], px[0, h - 1], px[w - 1, h - 1]]
    if all(c[3] < 40 for c in corners):
        return im

    # 用 BFS 从边缘刷掉浅色像素
    from collections import deque

    visited = bytearray(w * h)
    q = deque()

    def light(p):
        r, g, b, a = p
        return a > 0 and r > 200 and g > 200 and b > 200

    for x in range(w):
        q.append((x, 0))
        q.append((x, h - 1))
    for y in range(h):
        q.append((0, y))
        q.append((w - 1, y))

    while q:
        x, y = q.popleft()
        if x < 0 or y < 0 or x >= w or y >= h:
            continue
        idx = y * w + x
        if visited[idx]:
            continue
        visited[idx] = 1
        p = px[x, y]
        if not light(p):
            continue
        px[x, y] = (p[0], p[1], p[2], 0)
        q.append((x + 1, y))
        q.append((x - 1, y))
        q.append((x, y + 1))
        q.append((x, y - 1))

    return im


def make_bg(size: tuple, top=(56, 92, 190), bottom=(18, 32, 84)) -> Image.Image:
    """生成竖向渐变的特征色底（琴恩的深蓝）。"""
    w, h = size
    bg = Image.new("RGBA", size)
    px = bg.load()
    for y in range(h):
        t = y / max(1, h - 1)
        r = int(top[0] + (bottom[0] - top[0]) * t)
        g = int(top[1] + (bottom[1] - top[1]) * t)
        b = int(top[2] + (bottom[2] - top[2]) * t)
        for x in range(w):
            px[x, y] = (r, g, b, 255)
    return bg


def with_bg(art: Image.Image) -> Image.Image:
    """把透明头像叠到特征色底上。"""
    bg = make_bg(art.size)
    bg.alpha_composite(art.convert("RGBA"))
    return bg


def cover(im: Image.Image, size: tuple) -> Image.Image:
    tw, th = size
    w, h = im.size
    scale = max(tw / w, th / h)
    im2 = im.resize((max(1, int(w * scale + 0.5)), max(1, int(h * scale + 0.5))), Image.LANCZOS)
    w2, h2 = im2.size
    left = (w2 - tw) // 2
    top = (h2 - th) // 2
    return im2.crop((left, top, left + tw, top + th))


def make_locked(im: Image.Image) -> Image.Image:
    gray = im.convert("LA").convert("RGBA")
    gray = ImageEnhance.Brightness(gray).enhance(0.55)
    return gray


def main() -> int:
    os.makedirs(OUT, exist_ok=True)
    src = Image.open(SRC).convert("RGBA")
    print(f"源图: {src.size}")
    clean = remove_light_background(src)

    head = clean.crop(HEAD_BOX)
    portrait = clean.crop(PORTRAIT_BOX)

    icons = {
        "char_select_char_name.png": with_bg(cover(portrait, (132, 195))),
        "character_icon_char_name.png": cover(head, (128, 128)),
        "map_marker_char_name.png": cover(head, (128, 128)),
    }
    for name, img in icons.items():
        p = os.path.join(OUT, name)
        img.save(p, "PNG")
        print(f"✓ {name}  {img.size}")

    locked = make_locked(icons["char_select_char_name.png"])
    locked.save(os.path.join(OUT, "char_select_char_name_locked.png"), "PNG")
    print(f"✓ char_select_char_name_locked.png  {locked.size}")

    # 预览：放大后的头像 + 竖版，便于肉眼检查
    prev_w = 132 * 3 + 128 * 2 + 60
    prev_h = 195 * 3 + 40
    sheet = Image.new("RGB", (prev_w, prev_h), (30, 30, 34))
    x = 20
    for name in ("char_select_char_name.png", "char_select_char_name_locked.png"):
        im = Image.open(os.path.join(OUT, name)).convert("RGBA").resize((132 * 3, 195 * 3), Image.LANCZOS)
        sheet.paste(im, (x, 20), im)
        x += 132 * 3 + 20
    for name in ("character_icon_char_name.png", "map_marker_char_name.png"):
        im = Image.open(os.path.join(OUT, name)).convert("RGBA").resize((128 * 2, 128 * 2), Image.LANCZOS)
        sheet.paste(im, (x, 20), im)
        x += 128 * 2 + 20
    sheet.save(PREVIEW, "PNG")
    print(f"预览: {PREVIEW}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
