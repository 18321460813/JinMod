#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""解包白面（Hakumen）语音：vbtl_ha_0.pac / vbtl_ha_1.pac。

流程（和琴恩那批一致）：
  1. 从 pac 里拆出 xsb(索引) + xwb(数据)
  2. 用 vgmstream 按 subsong 逐条导出 wav（?n.wav）
  3. 用 xsb 里的 cue 名（ha000a…）按顺序重命名，并在名字里带上时长
"""
import os
import re
import shutil
import subprocess
import sys
import wave

sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac  # noqa: E402

GAME = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Sound\Voice"
ROOT = r"C:\dev\JinMod\art_src\reference\hakumen"
RAW = os.path.join(ROOT, "voice_raw")
OUT = os.path.join(ROOT, "voice")
CLI = r"C:\dev\JinMod\tools\vgmstream\vgmstream-cli.exe"

BANKS = ("vbtl_ha_0.pac", "vbtl_ha_1.pac")


def cue_names(xsb: bytes):
    """从 xsb 里按出现顺序取 cue 名（ha000a 这种）。"""
    seen = []
    for m in re.finditer(rb"[ -~]{4,}", xsb):
        s = m.group().decode("latin1")
        if re.fullmatch(r"ha\d{3}[a-z]", s) and s not in seen:
            seen.append(s)
    return seen


def duration(path: str) -> float:
    with wave.open(path, "rb") as w:
        return w.getnframes() / w.getframerate()


def main() -> int:
    os.makedirs(RAW, exist_ok=True)
    os.makedirs(OUT, exist_ok=True)
    total = 0

    for pac in BANKS:
        src = os.path.join(GAME, pac)
        if not os.path.exists(src):
            print("缺失", pac)
            continue

        tag = pac.replace("vbtl_", "").replace(".pac", "")   # ha_0 / ha_1
        stage = os.path.join(RAW, tag)
        if os.path.isdir(stage):
            shutil.rmtree(stage)
        os.makedirs(stage)

        xsbs = []
        xwb = None
        for name, blob in iter_fpac(unwrap(open(src, "rb").read())):
            dst = os.path.join(stage, name)
            open(dst, "wb").write(blob)
            if name.lower().endswith(".xwb"):
                xwb = dst
            elif name.lower().endswith(".xsb"):
                xsbs.append(dst)

        if xwb is None:
            print(f"{pac}: 没有 xwb")
            continue

        outdir = os.path.join(OUT, tag)
        if os.path.isdir(outdir):
            shutil.rmtree(outdir)
        os.makedirs(outdir)

        print(f"导出 {pac} → {tag}")
        subprocess.run([CLI, "-S", "0", "-o", os.path.join(outdir, "?n.wav"), xwb],
                       capture_output=True)
        wavs = sorted((f for f in os.listdir(outdir) if f.endswith(".wav")),
                      key=lambda f: int(re.sub(r"\D", "", f) or 0))
        print(f"  vgmstream 导出 {len(wavs)} 条")

        names = []
        for x in xsbs:
            names.extend(cue_names(open(x, "rb").read()))
        print(f"  xsb 里的 cue 名 {len(names)} 个")

        if len(names) != len(wavs):
            print(f"  ⚠ 名字数({len(names)})和音频数({len(wavs)})对不上，按序号先命名，剩下的留原名")

        for i, f in enumerate(wavs):
            srcp = os.path.join(outdir, f)
            base = names[i] if i < len(names) else f"ha_unk{i + 1:03d}"
            newp = os.path.join(outdir, f"{base}（{duration(srcp):.2f}s）.wav")
            os.replace(srcp, newp)
        total += len(wavs)

    print(f"\n完成：共 {total} 条 → {OUT}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
