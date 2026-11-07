#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成「轻攻击」动作帧（jn200，6 帧）。

对齐规则：与待机/防御/受击**完全一致**
- 横向：每帧脚掌中心对齐画布中心
- 纵向：内容底边对齐 PAD 位置
- 画布与缩放复用 anims.json，不影响其它动作
"""
import json
import os
import struct
import sys

from PIL import Image

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
OUT = r"C:\dev\JinMod\JinMod\images\charui\anim"
PAD = 30
FRAME_COUNT = 6
PREFIX = "jn200"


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


def main() -> int:
    with open(os.path.join(OUT, "anims.json"), encoding="utf-8") as fh:
        meta = json.load(fh)
    scale = meta["scale"]
    canvas_w, canvas_h = meta["canvas"]

    pals = iter_hpl(os.path.join(GAME, "char_jn_pal.pac"))
    ext = pals["jn00_00.hpl"]

    frames = []
    for name, blob in iter_fpac(unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())):
        if not name.startswith(PREFIX + "_"):
            continue
        frames.append((name, hip_to_png(blob, ext)))
    frames.sort()
    frames = frames[:FRAME_COUNT]
    print(f"画布 {canvas_w}x{canvas_h} 缩放 {scale}，使用 {len(frames)} 帧")

    target_x = canvas_w / 2
    target_bottom = canvas_h - PAD

    for i, (name, img) in enumerate(frames):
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
        canvas.save(os.path.join(OUT, f"attack_{i:02d}.png"))
        print(f"  attack_{i:02d}.png 脚掌={sole(canvas)}")

    meta.setdefault("anims", {})["attack"] = {"frames": len(frames), "loop": False}
    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=1)

    print("完成")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
