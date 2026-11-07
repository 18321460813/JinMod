#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""提取 XWB 全部波形块，并尝试多种编码参数解码样本。"""
import os
import struct
import subprocess
import sys

OUT = r"C:\dev\JinMod\art_src\reference\jin\voice_raw"
xwb = open(os.path.join(OUT, "vbtl_jn_0.xwb"), "rb").read()
DATA_START = 6400

# ---- 1. 找波形表 ----
TABLE_START = 0x90
entries = []
pos = TABLE_START
prev_end = 0
while pos + 24 <= DATA_START:
    a, b, c, off, ln, e = struct.unpack_from("<6I", xwb, pos)
    if off != prev_end or ln <= 0 or off + ln > len(xwb) - DATA_START:
        break
    entries.append((off, ln, a, b, c))
    prev_end = off + ln
    pos += 24

print(f"波形条目: {len(entries)} 条，覆盖 {prev_end} 字节（数据区 {len(xwb)-DATA_START}）")
print("前 5 条:", [(o, l) for o, l, *_ in entries[:5]])
print("后 3 条:", [(o, l) for o, l, *_ in entries[-3:]])
print("记录里的其它字段（前 3 条）:", [(hex(a), hex(b), hex(c)) for _, _, a, b, c in entries[:3]])

# ---- 2. 元数据区 ----
print("\n元数据区 0xBB8-0xC4C 前 64 字节:")
print(" ", xwb[3000:3064].hex(" "))

# ---- 3. 数据特征 ----
first_off, first_len = entries[0][0], entries[0][1]
blob = xwb[DATA_START + first_off: DATA_START + first_off + first_len]
print(f"\n第 0 条波形 {first_len} 字节，头 48 字节:")
print(" ", blob[:48].hex(" "))

# ---- 4. 暴力尝试解码 ----
import imageio_ffmpeg
ffmpeg = imageio_ffmpeg.get_ffmpeg_exe()

def wrap_wav(data, tag, channels, rate, bits, block_align, extra=b""):
    fmt = struct.pack("<HHIIHH", tag, channels, rate,
                      rate * block_align // max(1, bits) * bits // 8 if bits else rate,
                      block_align, bits) + extra
    # 简化：直接用给定 byteRate
    byte_rate = rate * block_align // 256
    fmt = struct.pack("<HHIIHH", tag, channels, rate, byte_rate, block_align, bits) + extra
    body = b"WAVE" + b"fmt " + struct.pack("<I", len(fmt)) + fmt + b"data" + struct.pack("<I", len(data)) + data
    return b"RIFF" + struct.pack("<I", len(body)) + body

trial = os.path.join(OUT, "_trial.wav")
results = []
for tag, label, bits, align in ((0x11, "IMA ADPCM", 4, 512), (0x11, "IMA ADPCM", 4, 1024),
                                (2, "MS ADPCM", 4, 512), (0x69, "Xbox ADPCM", 4, 36),
                                (1, "PCM16", 16, 2)):
    wav = wrap_wav(blob, tag, 1, 44100, bits, align)
    open(trial, "wb").write(wav)
    out = os.path.join(OUT, "_trial_out.wav")
    r = subprocess.run([ffmpeg, "-y", "-i", trial, "-f", "wav", out],
                       capture_output=True)
    ok = r.returncode == 0 and os.path.exists(out)
    size = os.path.getsize(out) if ok else 0
    results.append((label, align, ok, size, r.stderr.decode("utf8", "ignore")[-200:] if not ok else ""))
    print(f"\n{label} blockAlign={align}: {'成功' if ok else '失败'} 输出 {size} 字节")
    if not ok:
        print("  ", r.stderr.decode("utf8", "ignore").strip().splitlines()[-1][:150])
