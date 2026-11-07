#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 Q 版琴恩做成「须佐之男」遗物图标。

输出（覆盖 JinMod/images/relics/）：
  suzanoo.png            94x94
  big/suzanoo.png        256x256
  suzanoo_outline.png    94x94（白色剪影，用于高亮/发光）
"""
import os

from PIL import Image

SRC = r"C:\dev\JinMod\art_src\reference\jin\gallery\art_chibi_01jn.png"
OUT = r"C:\dev\JinMod\JinMod\images\relics"

# 留白比例（四周各留 4%，遗物图标习惯留点边）
PADDING = 0.04


def fit_on_square(im: Image.Image, size: int) -> Image.Image:
    """等比缩放到 size x size 画布内，居中，保持透明。"""
    canvas = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    inner = int(size * (1 - PADDING * 2))
    w, h = im.size
    scale = min(inner / w, inner / h)
    im2 = im.resize((max(1, int(w * scale)), max(1, int(h * scale))), Image.LANCZOS)
    canvas.alpha_composite(im2, ((size - im2.width) // 2, (size - im2.height) // 2))
    return canvas


def main() -> int:
    os.makedirs(os.path.join(OUT, "big"), exist_ok=True)

    im = Image.open(SRC).convert("RGBA")
    bbox = im.getchannel("A").getbbox()
    if bbox:
        im = im.crop(bbox)
    print(f"裁到内容区域: {im.size}")

    small = fit_on_square(im, 94)
    big = fit_on_square(im, 256)

    small.save(os.path.join(OUT, "suzanoo.png"), "PNG")
    big.save(os.path.join(OUT, "big", "suzanoo.png"), "PNG")
    print("✓ suzanoo.png 94x94")
    print("✓ big/suzanoo.png 256x256")

    # 白色剪影（取 alpha 做轮廓）
    alpha = small.getchannel("A")
    outline = Image.new("RGBA", small.size, (255, 255, 255, 0))
    outline.putalpha(alpha)
    outline.save(os.path.join(OUT, "suzanoo_outline.png"), "PNG")
    print("✓ suzanoo_outline.png 94x94")

    # 预览
    prev = Image.new("RGB", (94 * 3 + 256 + 80, 300), (26, 26, 30))
    prev.paste(small, (20, 20), small)
    prev.paste(outline, (20 + 94 + 20, 20), outline)
    prev.paste(big.resize((256, 256), Image.LANCZOS), (20 + 94 * 2 + 40, 20), big.resize((256, 256), Image.LANCZOS))
    p = r"C:\dev\JinMod\art_src\reference\_relic_preview.png"
    prev.save(p, "PNG")
    print(f"预览: {p}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
