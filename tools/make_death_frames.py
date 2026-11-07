#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""生成「死亡」动作帧（jn620 的 9 帧：站立 → 跪倒）。

要点：
- jn060_01add / jn060_03add 是叠加层，合成到对应帧上
- 按原作每帧的 (xoff, yoff) 摆放，保留真实的倒下位移
- 第 0 帧的脚掌对齐到与其它动作相同的位置
- 逐帧微调请改 visuals.json 的 FrameOffsets.death
"""
import json
import os
import re
import struct
import sys

from PIL import Image

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
OUT = r"C:\dev\JinMod\JinMod\images\charui\anim"
PAD = 30
PREFIX = "jn620"


def main() -> int:
    with open(os.path.join(OUT, "anims.json"), encoding="utf-8") as fh:
        meta = json.load(fh)
    scale = meta["scale"]
    canvas_w, canvas_h = meta["canvas"]
    print(f"复用画布 {canvas_w}x{canvas_h}，缩放 {scale}")

    pals = iter_hpl(os.path.join(GAME, "char_jn_pal.pac"))
    ext = pals["jn00_00.hpl"]

    raw = {}
    for name, blob in iter_fpac(unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())):
        if not name.startswith(PREFIX + "_"):
            continue
        m = re.match(rf"{PREFIX}_(\d+)(add)?\.hip$", name)
        if not m:
            continue
        h2 = struct.unpack_from("<8I", blob, 32)
        raw[name] = (hip_to_png(blob, ext), h2[2], h2[3])

    # 基础帧编号排序
    idxs = sorted({int(m.group(1)) for n in raw
                   for m in [re.match(rf"{PREFIX}_(\d+)(add)?\.hip$", n)] if m and not m.group(2)})
    print(f"基础帧 {len(idxs)} 个: {idxs}")

    def compose(i):
        """第 i 帧：底图 + 可选叠加层，换算到同一坐标系。"""
        base_name = f"{PREFIX}_{i:02d}.hip"
        add_name = f"{PREFIX}_{i:02d}add.hip"
        img_b, xb, yb = raw[base_name]

        if add_name not in raw:
            return img_b, xb, yb

        img_a, xa, ya = raw[add_name]
        # 两层的画布坐标 → 合成到一张画布
        left = min(xb, xa)
        top = min(yb, ya)
        right = max(xb + img_b.width, xa + img_a.width)
        bottom = max(yb + img_b.height, ya + img_a.height)
        canvas = Image.new("RGBA", (right - left, bottom - top), (0, 0, 0, 0))
        canvas.alpha_composite(img_b, (xb - left, yb - top))
        canvas.alpha_composite(img_a, (xa - left, ya - top))
        return canvas, left, top

    frames = [compose(i) for i in idxs]
    for i, (img, xo, yo) in enumerate(frames):
        print(f"  帧 {i}: 图 {img.size} 原点 ({xo},{yo})")

    # 第 0 帧脚掌位置
    img0, xoff0, yoff0 = frames[0]
    bb0 = img0.getchannel("A").getbbox()
    sole0 = None
    if bb0:
        a0 = img0.getchannel("A").load()
        for y in range(bb0[3] - 1, max(bb0[1], bb0[3] - 40), -1):
            xs = [x for x in range(img0.width) if a0[x, y] > 24]
            if xs:
                sole0 = (min(xs) + max(xs)) / 2
                break

    # 摆放：每帧底边对齐画布底线（不缩放，绝不超出画布）
    # 横向保留原作的位移趋势，起点用第 0 帧脚掌居中
    target_x = canvas_w / 2
    target_bottom = canvas_h - PAD

    for i, (img, xoff, yoff) in enumerate(frames):
        sw = int(round(img.width * scale))
        sh = int(round(img.height * scale))
        scaled = img.resize((sw, sh), Image.LANCZOS)
        bbox = img.getchannel("A").getbbox()

        dx = (xoff - xoff0) * scale
        if sole0 is None or bbox is None:
            x = (canvas_w - sw) // 2
        else:
            x = int(round(target_x - sole0 * scale + dx))
        y = target_bottom - sh

        canvas = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
        canvas.alpha_composite(scaled, (x, y))
        canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)
        canvas.save(os.path.join(OUT, f"death_{i:02d}.png"))
        print(f"  帧 {i}: 画布位置 ({x},{y}) 尺寸 {sw}x{sh}")

    meta.setdefault("anims", {})["death"] = {"frames": len(frames), "loop": False}
    with open(os.path.join(OUT, "anims.json"), "w", encoding="utf-8") as fh:
        json.dump(meta, fh, ensure_ascii=False, indent=1)
    print(f"完成：{len(frames)} 帧")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
