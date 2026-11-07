#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
BBCF HIP 纹理提取器（个人参考用）

格式依据 dantarion/bbtools 的 extractHip.py：
  "HIP\0" + 7 个 u32 头字段
  DATA[2] == 0  -> RAW RLE：每像素 4 字节 (B,G,R,A) + 1 字节重复次数
  尺寸 = (DATA[3], DATA[4])

外层若是 DFAS 包装，则先 zlib 解压。

用法:
  python hip_extract.py --input a.pac --outdir out
  python hip_extract.py --dir "D:\\...\\Gallery" --pattern "jn" --outdir out
"""

import argparse
import os
import struct
import zlib

from PIL import Image


def unwrap(data: bytes) -> bytes:
    """解开 DFAS → FPAC 外层包装，返回内层数据。"""
    cur = data
    for _ in range(3):
        if cur[:4] != b"DFAS":
            break
        off = -1
        for i in range(8, 96):
            if cur[i:i + 2] in (b"\x78\x01", b"\x78\x5e", b"\x78\x9c", b"\x78\xda"):
                off = i
                break
        if off < 0:
            break
        try:
            cur = zlib.decompress(cur[off:])
        except Exception:
            break
    return cur


def hip_to_image(hip: bytes):
    if hip[:4] != b"HIP\x00":
        raise ValueError(f"不是 HIP 数据: {hip[:8]!r}")
    data = struct.unpack_from("<7I", hip, 4)
    mode = data[2]
    if mode != 0:
        raise ValueError(f"调色板模式（mode={mode}），需要单独的 .hpl 调色板文件，暂不支持")

    canvas_w, canvas_h = data[3], data[4]
    body = hip[4 + 0x1C:]

    # RLE 解码：4 字节 BGRA + 1 字节次数
    out = bytearray(canvas_w * canvas_h * 4)
    pos = 0
    i = 0
    n = len(body)
    total = canvas_w * canvas_h
    while i + 5 <= n and pos < total:
        b, g, r, a = body[i], body[i + 1], body[i + 2], body[i + 3]
        count = body[i + 4]
        i += 5
        px = bytes((r, g, b, a))
        if count == 0:
            count = 1
        if pos + count > total:
            count = total - pos
        out[pos * 4:(pos + count) * 4] = px * count
        pos += count

    if pos < total:
        # 数据不足时补透明
        for k in range(pos, total):
            out[k * 4:k * 4 + 4] = b"\x00\x00\x00\x00"

    return Image.frombytes("RGBA", (canvas_w, canvas_h), bytes(out))


def extract(path: str, outdir: str, convert_png: bool = True) -> str:
    os.makedirs(outdir, exist_ok=True)
    raw = open(path, "rb").read()
    inner = unwrap(raw)
    off = inner.find(b"HIP\x00")
    if off < 0:
        raise ValueError("找不到 HIP 数据")
    hip = inner[off:]
    img = hip_to_image(hip)
    base = os.path.splitext(os.path.basename(path))[0]
    out = os.path.join(outdir, base + ".png")
    img.save(out)
    return out


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--input")
    ap.add_argument("--dir")
    ap.add_argument("--pattern", default="", help="只处理文件名包含该子串的")
    ap.add_argument("--outdir", required=True)
    args = ap.parse_args()

    targets = []
    if args.input:
        targets = [args.input]
    elif args.dir:
        for root, _, files in os.walk(args.dir):
            for fn in sorted(files):
                if not fn.lower().endswith(".pac"):
                    continue
                if args.pattern and args.pattern.lower() not in fn.lower():
                    continue
                targets.append(os.path.join(root, fn))

    ok = fail = skip = 0
    for t in targets:
        try:
            out = extract(t, args.outdir)
            print(f"OK   {os.path.basename(t)} -> {os.path.basename(out)}")
            ok += 1
        except ValueError as e:
            if "调色板" in str(e):
                skip += 1
            else:
                print(f"FAIL {os.path.basename(t)}: {e}")
                fail += 1
        except Exception as e:
            print(f"FAIL {os.path.basename(t)}: {e}")
            fail += 1

    print(f"\n完成：成功 {ok}，跳过（调色板模式）{skip}，失败 {fail}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
