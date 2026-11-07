#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成「超载」动作帧（jn333 前 11 帧，站姿超载）。

对齐方式：使用 BBCF 每帧自带的 x 偏移（HIP 头 DATA[9]），
这是原作的对齐基准，不做任何检测或互相关。

- 前 11 帧 = 站姿超载（蹲姿帧不使用）
- 复用现有画布与缩放，不影响其它动作
- 输出镜像（与其它动作朝向一致）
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
FRAME_COUNT = 11
PREFIX = "jn333"


def main() -> int:
    with open(os.path.join(OUT, "anims.json"), encoding="utf-8") as fh:
        meta = json.load(fh)
    scale = meta["scale"]
    canvas_w, canvas_h = meta["canvas"]
    print(f"复用画布 {canvas_w}x{canvas_h}，缩放 {scale}")

    pals = iter_hpl(os.path.join(GAME, "char_jn_pal.pac"))
    ext = pals["jn00_00.hpl"]

    frames = []
    for name, blob in iter_fpac(unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())):
        if not name.startswith(PREFIX + "_"):
            continue
        h1 = struct.unpack_from("<7I", blob, 4)
        h2 = struct.unpack_from("<8I", blob, 32)
        img = hip_to_png(blob, ext)
        frames.append((name, img, h1[3], h2[2], h2[3]))

    frames.sort(key=lambda t: t[0])
    frames = frames[:FRAME_COUNT]
    print(f"取前 {len(frames)} 帧")

    # 按原作 (xoff, yoff) 摆放：先算所有帧的包围盒，再整体居中
    placed = []
    for name, img, src_canvas_w, xoff, yoff in frames:
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        placed.append((name, img.resize((sw, sh), Image.LANCZOS),
                       int(round(xoff * scale)), int(round(yoff * scale))))

    # 内容可能比画布高（这套动作有跃起），必要时只对本动作等比缩小
    content_h0 = max(py + im.height for _, im, _, py in placed) - min(py for _, _, _, py in placed)
    limit = canvas_h - PAD
    if content_h0 > limit:
        shrink = limit / content_h0
        print(f"内容高 {content_h0} > 可用 {limit}，整体缩小到 {shrink:.3f}")
        scale2 = scale * shrink
        placed = []
        for name, img, src_canvas_w, xoff, yoff in frames:
            sw = int(round(img.width * scale2))
            sh = int(round(img.height * scale2))
            placed.append((name, img.resize((sw, sh), Image.LANCZOS),
                           int(round(xoff * scale2)), int(round(yoff * scale2))))

    min_x = min(px for _, _, px, _ in placed)
    min_y = min(py for _, _, _, py in placed)
    max_x = max(px + im.width for _, im, px, _ in placed)
    max_y = max(py + im.height for _, im, _, py in placed)
    content_w = max_x - min_x
    content_h = max_y - min_y

    tx = int(round((canvas_w - content_w) / 2 - min_x))
    ty = int(round((canvas_h - PAD - content_h) - min_y))
    print(f"整体位移 tx={tx} ty={ty}，内容 {content_w}x{content_h}")

    for i, (name, im, px, py) in enumerate(placed):
        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        canvas.alpha_composite(im, (px + tx, py + ty))
        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"overload_{i:02d}.png"))

    meta.setdefault("anims", {})["overload"] = {"frames": len(frames), "loop": False}
    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=1)

    off_path = os.path.join(OUT, "offsets.json")
    if os.path.exists(off_path):
        with open(off_path, encoding="utf-8") as fh:
            offs = json.load(fh)
        offs["overload"] = [0.0] * len(frames)
        with open(off_path, "w", encoding="utf-8") as fh:
            json.dump(offs, fh, ensure_ascii=False, indent=1)

    print("完成")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
