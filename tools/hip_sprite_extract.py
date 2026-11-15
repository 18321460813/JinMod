#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""解包 BBCF 角色动作精灵（char_<id>_img.pac 里的调色板 HIP）。

格式：
  FPAC 容器 → 每个条目是 .hip
  HIP 头：magic(4) + 28 字节(7×u32) + 32 字节(8×u32) + 1024 字节调色板(BGRA×256)
  DATA[2] > 0 表示索引色；DATA[7]/DATA[8] = 图像宽高
  像素：RLE (索引1字节, 次数1字节)

用法：
  python hip_sprite_extract.py --img char_jn_img.pac --outdir out --limit 5
  python hip_sprite_extract.py --img char_jn_img.pac --outdir out --filter jn000
"""

import argparse
import os
import struct
import zlib

from PIL import Image


def unwrap(data: bytes) -> bytes:
    cur = data
    for _ in range(3):
        if cur[:4] != b"DFAS":
            break
        off = next((i for i in range(8, 96)
                    if cur[i:i + 2] in (b"\x78\x01", b"\x78\x5e", b"\x78\x9c", b"\x78\xda")), -1)
        if off < 0:
            break
        try:
            cur = zlib.decompress(cur[off:])
        except Exception:
            break
    return cur


def iter_fpac(data: bytes):
    base = 0
    if data[:4] != b"FPAC":
        base = 0x48
        if data[base:base + 4] != b"FPAC":
            raise ValueError("not FPAC")
    dstart, total, count = struct.unpack_from("<3I", data, base + 4)
    unk1, strsize, unk3, unk4 = struct.unpack_from("<4I", data, base + 16)
    if count == 0:
        return
    entry_size = (dstart - 0x20) // count
    entries = []
    for i in range(count):
        off = base + 0x20 + i * entry_size
        name = data[off:off + strsize].split(b"\x00")[0].decode("latin1", "replace")
        fid, foff, fsize = struct.unpack_from("<3I", data, off + strsize)
        entries.append((name, foff, fsize, fid))
    for i, (name, foff, fsize, fid) in enumerate(entries):
        start = base + dstart + foff
        end = base + dstart + (entries[i + 1][1] if i + 1 < len(entries) else total - dstart)
        yield name, data[start:end]


def iter_hpl(pal_pac: str):
    """解析 char_<id>_pal.pac，返回 {名称: 1024字节调色板}。"""
    data = unwrap(open(pal_pac, "rb").read())
    base = 0
    if data[:4] != b"FPAC":
        base = 0x48
    dstart, total, count = struct.unpack_from("<3I", data, base + 4)
    entry_size = (dstart - 0x20) // count
    palettes = {}
    for i in range(count):
        off = base + 0x20 + i * entry_size
        name = data[off:off + 16].split(b"\x00")[0].decode("latin1", "replace")
        fid, foff, fsize = struct.unpack_from("<3I", data, off + 0x10)
        start = base + dstart + foff
        palettes[name] = data[start:start + fsize]
    return palettes


def hip_to_png(hip: bytes, ext_pal: bytes | None = None, legacy_zero: bool = False) -> Image.Image:
    if hip[:4] != b"HIP\x00":
        raise ValueError("not HIP")

    h1 = struct.unpack_from("<7I", hip, 4)      # DATA[0..6]
    mode = h1[2]
    canvas_w, canvas_h = h1[3], h1[4]
    h2 = struct.unpack_from("<8I", hip, 32)     # DATA[7..14]
    width, height = h2[0], h2[1]

    if mode == 0:
        # 直接色：BGRA + 次数
        body = hip[4 + 0x1C:]
        out = bytearray(canvas_w * canvas_h * 4)
        pos = i = 0
        total = canvas_w * canvas_h
        while i + 5 <= len(body) and pos < total:
            b, g, r, a = body[i], body[i+1], body[i+2], body[i+3]
            cnt = body[i+4]
            i += 5
            if cnt == 0:          # 0 = 空段（不是 1 像素！当成 1 会让后面整体错位）
                if not legacy_zero:
                    continue
                cnt = 1
            if pos + cnt > total:
                cnt = total - pos
            out[pos*4:(pos+cnt)*4] = bytes((r, g, b, a)) * cnt
            pos += cnt
        return Image.frombytes("RGBA", (canvas_w, canvas_h), bytes(out))

    # 索引色：优先用外部 .hpl 调色板（0x20 头 + 256×BGRA）
    if ext_pal is not None and len(ext_pal) >= 0x20 + 1024:
        src = ext_pal[0x20:0x20 + 1024]
    else:
        src = hip[4 + 0x1C + 0x20: 4 + 0x1C + 0x20 + 1024]
    palette = []
    for k in range(256):
        b, g, r, a = src[k*4: k*4 + 4]
        palette.append((r, g, b, a))
    # 索引 0 视为透明
    r0, g0, b0, _ = palette[0]
    palette[0] = (r0, g0, b0, 0)
    pal_off = 4 + 0x1C + 0x20
    body = hip[pal_off + 1024:]
    total = width * height
    out = bytearray(total * 4)
    pos = i = 0
    n = len(body)
    while i + 2 <= n and pos < total:
        idx = body[i]
        cnt = body[i+1]
        i += 2
        if cnt == 0:              # 0 = 空段（BBCF 里 (0,0) 是分隔标记，不占像素）
            if not legacy_zero:
                continue
            cnt = 1
        if pos + cnt > total:
            cnt = total - pos
        r, g, b, a = palette[idx]
        out[pos*4:(pos+cnt)*4] = bytes((r, g, b, a)) * cnt
        pos += cnt
    return Image.frombytes("RGBA", (width, height), bytes(out))


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--img", required=True, help="char_<id>_img.pac")
    ap.add_argument("--outdir", required=True)
    ap.add_argument("--filter", default="", help="只导出名字包含该子串的")
    ap.add_argument("--limit", type=int, default=0)
    ap.add_argument("--pal", default="", help="char_<id>_pal.pac")
    ap.add_argument("--palette", default="jn00_00", help="使用哪个调色板")
    ap.add_argument("--legacy-zero", action="store_true", help="按旧行为把 (0,0) 空段当成 1 像素（用于复现修复前的输出）")
    ap.add_argument("--auto", action="store_true",
                    help="自动选择：特效图(名字含 ef)用内嵌调色板，人物用外部")
    args = ap.parse_args()

    palettes = {}
    if args.pal:
        palettes = iter_hpl(args.pal)
        print(f"调色板数量: {len(palettes)}")
    ext_pal = palettes.get(args.palette + ".hpl") if palettes else None
    if palettes and ext_pal is None:
        print(f"警告: 找不到调色板 {args.palette}，改用内嵌")

    os.makedirs(args.outdir, exist_ok=True)
    entries = list(iter_fpac(unwrap(open(args.img, "rb").read())))
    print(f"容器内条目: {len(entries)}")

    done = fail = 0
    for name, blob in entries:
        if args.filter and args.filter.lower() not in name.lower():
            continue
        if args.limit and done >= args.limit:
            break
        try:
            use_pal = ext_pal
            if args.auto and "ef" in name.lower():
                use_pal = None
            im = hip_to_png(blob, use_pal, legacy_zero=args.legacy_zero)
            im.save(os.path.join(args.outdir, os.path.splitext(name)[0] + ".png"))
            done += 1
            if done <= 5 or done % 100 == 0:
                print(f"  ✓ {name}  {im.size}")
        except Exception as e:
            fail += 1
            if fail <= 3:
                print(f"  ✗ {name}: {e}")

    print(f"完成：成功 {done}，失败 {fail}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
