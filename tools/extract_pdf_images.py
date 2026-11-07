#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""导出 PDF 画集里的所有内嵌图片 + 生成页码索引。

用法:
  python extract_pdf_images.py --pdf "xxx.pdf" --outdir out
"""
import argparse
import os

import pymupdf


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--pdf", required=True)
    ap.add_argument("--outdir", required=True)
    ap.add_argument("--min-size", type=int, default=600, help="最小边像素，过滤小图标")
    args = ap.parse_args()

    os.makedirs(args.outdir, exist_ok=True)
    doc = pymupdf.open(args.pdf)

    seen = set()
    index_lines = ["页码\t文件\t尺寸\t说明"]
    count = 0

    for page_no in range(doc.page_count):
        page = doc[page_no]
        caption = page.get_text().strip().replace("\n", " ")
        caption = " ".join(caption.split())
        for img_no, info in enumerate(page.get_images(full=True), start=1):
            xref = info[0]
            if xref in seen:
                continue
            try:
                pix = pymupdf.Pixmap(doc, xref)
                if pix.width < args.min_size and pix.height < args.min_size:
                    continue
                # 统一转成 RGB（画集里的图常是 CMYK/DeviceN，PNG 存不了）
                try:
                    if pix.alpha or pix.colorspace is None or pix.colorspace.n not in (3,):
                        pix = pymupdf.Pixmap(pymupdf.csRGB, pix)
                except Exception:
                    pass
                if pix.alpha:
                    pix = pymupdf.Pixmap(pix, 0)  # 去掉 alpha 通道
                fname = f"p{page_no + 1:03d}_{img_no:02d}_{pix.width}x{pix.height}.png"
                pix.save(os.path.join(args.outdir, fname))
                seen.add(xref)
                count += 1
                index_lines.append(f"{page_no + 1}\t{fname}\t{pix.width}x{pix.height}\t{caption[:100]}")
                print(f"OK p{page_no + 1:>3} -> {fname}")
            except Exception as e:
                print(f"FAIL p{page_no + 1} xref={xref}: {e}")

    idx_path = os.path.join(args.outdir, "_页码索引.txt")
    with open(idx_path, "w", encoding="utf-8-sig") as f:
        f.write("\n".join(index_lines))
    print(f"\n共导出 {count} 张图片 -> {args.outdir}")
    print(f"索引: {idx_path}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
