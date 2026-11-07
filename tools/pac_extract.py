#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
BBCF .pac 提取器（个人参考用）
--------------------------------
ASW 的 pac 容器：前面若干字节头部，后面跟 zlib 流。
本脚本不猜固定偏移，而是扫描前 128 字节里的 zlib 魔数，
解压后再根据内容魔数判断类型（DDS / HIP / 嵌套 PAC / 原始）。

用法：
  python pac_extract.py --input a.pac --outdir out --png
  python pac_extract.py --dir "D:\\...\\data\\Story\\CG" --outdir out --png
"""

import argparse
import io
import os
import zlib

from PIL import Image

ZLIB_MAGICS = (b"\x78\x01", b"\x78\x5e", b"\x78\x9c", b"\x78\xda")


def find_zlib_offset(data: bytes, limit: int = 128) -> int:
    for i in range(min(limit, len(data) - 1)):
        if data[i:i + 2] in ZLIB_MAGICS:
            return i
    return -1


def try_decompress(data: bytes, offset: int):
    for wbits in (15, -15):
        try:
            return zlib.decompress(data[offset:], wbits)
        except Exception:
            continue
    try:
        d = zlib.decompressobj()
        return d.decompress(data[offset:])
    except Exception:
        return None


def sniff(payload: bytes) -> str:
    if payload[:4] == b"DDS ":
        return "dds"
    if payload[:3] == b"HIP":
        return "hip"
    if payload[:4] in (b"PAC\x00", b"DFAS"):
        return "pac"
    if payload[:8] == b"\x89PNG\r\n\x1a\n":
        return "png"
    if payload[:2] == b"BM":
        return "bmp"
    return "bin"


def extract_pac(path: str, outdir: str, convert_png: bool = False, depth: int = 0) -> list:
    """返回写出的文件路径列表。"""
    os.makedirs(outdir, exist_ok=True)
    with open(path, "rb") as f:
        data = f.read()

    off = find_zlib_offset(data)
    payload = None
    if off >= 0:
        payload = try_decompress(data, off)
    if payload is None:
        payload = data  # 未压缩

    kind = sniff(payload)
    base = os.path.splitext(os.path.basename(path))[0]

    if kind == "pac" and depth < 2:
        tmp = os.path.join(outdir, base + "_inner.pac")
        with open(tmp, "wb") as f:
            f.write(payload)
        return extract_pac(tmp, outdir, convert_png, depth + 1)

    written = []
    if kind == "dds":
        raw = os.path.join(outdir, base + ".dds")
        with open(raw, "wb") as f:
            f.write(payload)
        written.append(raw)
        if convert_png:
            out = os.path.join(outdir, base + ".png")
            try:
                Image.open(io.BytesIO(payload)).save(out)
                written.append(out)
            except Exception as e:
                print(f"  ! DDS 转 PNG 失败 {base}: {e}")
    elif kind == "png":
        out = os.path.join(outdir, base + ".png")
        with open(out, "wb") as f:
            f.write(payload)
        written.append(out)
    else:
        out = os.path.join(outdir, base + "." + kind)
        with open(out, "wb") as f:
            f.write(payload)
        written.append(out)

    return written


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--input", help="单个 .pac 文件")
    ap.add_argument("--dir", help="批量：目录（递归）")
    ap.add_argument("--outdir", required=True)
    ap.add_argument("--png", action="store_true", help="DDS 顺便转 PNG")
    args = ap.parse_args()

    targets = []
    if args.input:
        targets = [args.input]
    elif args.dir:
        for root, _, files in os.walk(args.dir):
            for fn in sorted(files):
                if fn.lower().endswith(".pac"):
                    targets.append(os.path.join(root, fn))
    else:
        print("需要 --input 或 --dir")
        return 1

    ok = 0
    for t in targets:
        try:
            outs = extract_pac(t, args.outdir, args.png)
            print(f"OK {os.path.basename(t)} -> " + ", ".join(os.path.basename(o) for o in outs))
            ok += 1
        except Exception as e:
            print(f"FAIL {os.path.basename(t)}: {e}")
    print(f"done: {ok}/{len(targets)}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
