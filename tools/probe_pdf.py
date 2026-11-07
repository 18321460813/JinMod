#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""探测 PDF 画集结构：页数、每页图片数量与尺寸、前几页文字。"""
import sys
import pymupdf

path = sys.argv[1]
doc = pymupdf.open(path)
print(f"文件: {path}")
print(f"页数: {doc.page_count}")
print(f"元数据: {doc.metadata}")

total_imgs = 0
big = []
for i in range(doc.page_count):
    page = doc[i]
    imgs = page.get_images(full=True)
    total_imgs += len(imgs)
    for info in imgs:
        xref = info[0]
        try:
            w, h = info[2], info[3]
        except Exception:
            w = h = 0
        if w >= 800 or h >= 800:
            big.append((i + 1, xref, w, h))
print(f"图片对象总数: {total_imgs}")
print(f"其中 >=800px 的: {len(big)}")
print("\n前 15 张较大的图片（页码, xref, 宽, 高）:")
for row in big[:15]:
    print(f"  p{row[0]:>3}  xref={row[1]:>4}  {row[2]}x{row[3]}")

print("\n前 6 页文字预览:")
for i in range(min(6, doc.page_count)):
    t = doc[i].get_text().strip().replace("\n", " / ")
    print(f"  p{i+1}: {t[:120]}")
