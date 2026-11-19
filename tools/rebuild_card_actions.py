#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用新解码器重建卡牌动作帧（冻牙冰刃 / 虚空刃雪风 / 五闪）。

原生成器 make_card_action_frames.py 读的是旧素材目录
`D:\\JinMod\\JinMod-素材-v0.1.0\\anim`（不在本机）。这里：
  1. 从游戏 pac 用**新解码器**解出需要的帧，按它要的目录结构摆好（shim）
  2. 复制一份生成器，把 PKG / OUT 指到新位置，并去掉 @num 的 void_od_flash
     （那 4 帧是手绘特效，跟解码无关，保留原样）
  3. 跑生成器
"""
import os
import re
import shutil
import subprocess
import sys

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
ANIM = r"C:\dev\JinMod\JinMod\images\charui\anim"
TOOLS = r"C:\dev\JinMod\tools"
SHIM = os.path.join(os.environ["TEMP"], "jin_anim_src")

# 目录名 → [(源前缀, 起始帧, 张数, 输出命名从几开始)]
PLAN = {
    "冻牙冰刃": [("jn430", 0, 27, 0)],
    "冻牙冰刃OD": [("jn330", 0, 27, 0)],
    "虚空刃雪风": [("jn432", 0, 8, 0)],
    "虚空刃雪风当身": [("jn433", 0, 37, 0)],
    os.path.join("虚空刃雪风过载", "1_架势"): [("jn432", 0, 3, 0)],
    os.path.join("虚空刃雪风过载", "2_一闪拔刀"): [("jn433", 0, 14, 0)],
    os.path.join("虚空刃雪风过载", "4_二闪拔刀"): [("jn433", 2, 4, 0)],
    os.path.join("虚空刃雪风过载", "6_五闪收刀"): [("jn414", 9, 6, 0)],
}


def main() -> int:
    pals = iter_hpl(os.path.join(GAME, "char_jn_pal.pac"))
    ext = pals["jn00_00.hpl"]
    blobs = unwrap(open(os.path.join(GAME, "char_jn_img.pac"), "rb").read())
    cache = {name[:-4]: blob for name, blob in iter_fpac(blobs)}

    if os.path.isdir(SHIM):
        shutil.rmtree(SHIM)
    total = 0
    for folder, specs in PLAN.items():
        out = os.path.join(SHIM, folder)
        os.makedirs(out, exist_ok=True)
        for prefix, start, count, name_from in specs:
            for k in range(count):
                key = f"{prefix}_{start + k:02d}"
                blob = cache.get(key)
                if blob is None:
                    print("缺帧", key)
                    continue
                img = hip_to_png(blob, ext)          # 新解码
                img.save(os.path.join(out, f"{prefix}_{name_from + k:02d}.png"))
                total += 1
    print(f"shim 完成：{total} 张 → {SHIM}")

    # 去掉 BBCF 口型部件（贴在 x=0 的下半脸碎块），否则会原样进成品帧
    strip = os.path.join(os.path.dirname(os.path.abspath(__file__)), "strip_corner_piece.py")
    subprocess.run([sys.executable, strip, "--dirname", SHIM, "--apply"], check=False)

    # 复制生成器并改路径
    src_path = os.path.join(TOOLS, "make_card_action_frames.py")
    text = open(src_path, encoding="utf-8").read()
    text = text.replace('PKG = r"D:\\JinMod\\JinMod-素材-v0.1.0\\anim"', f'PKG = r"{SHIM}"')
    text = text.replace('OUT = r"D:\\JinMod\\JinMod\\JinMod\\images\\charui\\anim"', f'OUT = r"{ANIM}"')
    text = text.replace("def main() -> int:",
                        'def main() -> int:\n'
                        '    global ANIMS\n'
                        '    ANIMS = [s for s in ANIMS if s["anim"] != "void_od_flash"]')
    patched = os.path.join(os.environ["TEMP"], "make_card_action_frames_patched.py")
    with open(patched, "w", encoding="utf-8") as fh:
        fh.write(text)
    print("已生成补丁版生成器：", patched)

    env = dict(os.environ, PYTHONIOENCODING="utf-8")
    r = subprocess.run([sys.executable, patched], capture_output=True, text=True, encoding="utf-8", env=env)
    print(r.stdout[-3000:])
    if r.returncode != 0:
        print(r.stderr[-2000:])
    return r.returncode


if __name__ == "__main__":
    raise SystemExit(main())
