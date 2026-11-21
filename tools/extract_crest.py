# -*- coding: utf-8 -*-
"""解包 BBCF 角色纹章（cmn_bl_b_<id>.pac → dds），并生成透明版。

用法：python extract_crest.py jn ha rg
"""
import os
import sys

import numpy as np
from PIL import Image

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

BASE = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\common"
ROOT = r"C:\dev\JinMod\art_src\reference"


def extract(ch: str) -> None:
    pac = os.path.join(BASE, f"cmn_bl_b_{ch}.pac")
    if not os.path.exists(pac):
        print("缺失", pac)
        return

    dds = None
    for name, blob in iter_fpac(unwrap(open(pac, "rb").read())):
        inner = unwrap(blob)
        if inner[:4] == b"FPAC":
            for n2, b2 in iter_fpac(inner):
                if b2[:4] == b"DDS ":
                    dds = b2
        elif blob[:4] == b"DDS ":
            dds = blob
    if dds is None:
        print(f"{ch}: 没找到 dds")
        return

    outdir = os.path.join(ROOT, "hakumen" if ch == "ha" else "jin", "emblem")
    os.makedirs(outdir, exist_ok=True)

    raw = os.path.join(outdir, f"crest_{ch}_raw.dds")
    open(raw, "wb").write(dds)

    im = Image.open(raw).convert("RGBA")
    im.save(os.path.join(outdir, f"crest_{ch}.png"))

    # 黑底线条 → 透明版：用最大通道当 alpha，颜色按 alpha 归一化（保留线条原色）
    arr = np.array(im).astype(np.float32)
    rgb = arr[:, :, :3]
    lum = rgb.max(axis=2)
    alpha = np.clip(lum / max(1.0, lum.max()) * 255.0, 0, 255)
    # 颜色原样保留（线稿本来就是深蓝），亮度当 alpha；提亮一点点便于在浅色背景上看
    color = np.clip(rgb * 1.6, 0, 255)
    out = np.dstack([color, alpha]).astype(np.uint8)
    trans = Image.fromarray(out, "RGBA")

    # 顺便裁到有效区域
    bbox = trans.getchannel("A").point(lambda v: 255 if v > 8 else 0).getbbox()
    if bbox:
        trans = trans.crop(bbox)

    trans.save(os.path.join(outdir, f"crest_{ch}_alpha.png"))
    print(f"{ch}: {im.size} → crest_{ch}.png / crest_{ch}_alpha.png（{trans.size}）")


def main() -> int:
    chars = sys.argv[1:] or ["jn"]
    for ch in chars:
        extract(ch)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
