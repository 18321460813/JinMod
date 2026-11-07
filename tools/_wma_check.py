#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""检查 ffmpeg 是否支持 WMA / ASF，并尝试强制解码。"""
import os
import subprocess

import imageio_ffmpeg

ff = imageio_ffmpeg.get_ffmpeg_exe()
r = subprocess.run([ff, "-hide_banner", "-decoders"], capture_output=True)
dec = r.stdout.decode("utf8", "ignore")
print("WMA 解码器:")
for line in dec.splitlines():
    if "wma" in line.lower():
        print("  ", line.strip())

r2 = subprocess.run([ff, "-hide_banner", "-demuxers"], capture_output=True)
dem = r2.stdout.decode("utf8", "ignore")
print("\n相关解复用器:")
for line in dem.splitlines():
    low = line.lower()
    if "asf" in low or "wma" in low or "xwma" in low:
        print("  ", line.strip())

# 尝试：把原始数据当 data 流转 wma 解码
RAW = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
TMP = r"C:\dev\JinMod\art_src\reference\jin\voice\_测试"
os.makedirs(TMP, exist_ok=True)
bin0 = os.path.join(RAW, "..", "voice", "raw_blocks", "000.bin")
bin0 = os.path.abspath(bin0)
print("\n测试块:", bin0, os.path.getsize(bin0), "字节")

for extra in (["-f", "data", "-c:a", "wma2"], ["-f", "asf"], ["-f", "xwma"]):
    out = os.path.join(TMP, "_wma_try.wav")
    r3 = subprocess.run([ff, "-y", *extra, "-i", bin0, out], capture_output=True)
    ok = r3.returncode == 0 and os.path.exists(out)
    print(f"  {' '.join(extra)}: {'成功' if ok else '失败'}")
    if not ok:
        tail = r3.stderr.decode("utf8", "ignore").strip().splitlines()
        print("     ", tail[-1][:160] if tail else "")
