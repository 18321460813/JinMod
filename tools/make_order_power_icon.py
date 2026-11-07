#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用白面 Q 版做「秩序之力」遗物图标。

输出（覆盖 JinMod/images/relics/）：
  order_power.png            94x94
  big/order_power.png        256x256
  order_power_outline.png    94x94（白色剪影）
"""
import os

from PIL import Image

SRC = r"C:\dev\JinMod\art_src\reference\hakumen\hakumen_chibi.png"
OUT = r"C:\dev\JinMod\JinMod\images\relics"
PADDING = 0.04


def fit_on_square(im: Image.Image, size: int) -> Image.Image:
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
    print(f"内容区域: {im.size}")

    small = fit_on_square(im, 94)
    big = fit_on_square(im, 256)

    small.save(os.path.join(OUT, "order_power.png"), "PNG")
    big.save(os.path.join(OUT, "big", "order_power.png"), "PNG")
    print("✓ order_power.png 94x94")
    print("✓ big/order_power.png 256x256")

    alpha = small.getchannel("A")
    outline = Image.new("RGBA", small.size, (0, 0, 0, 0))
    white = Image.new("RGBA", small.size, (255, 255, 255, 255))
    outline.paste(white, (0, 0), alpha)
    outline.save(os.path.join(OUT, "order_power_outline.png"), "PNG")
    print("✓ order_power_outline.png 94x94")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
