from PIL import Image
from collections import deque
import os

src = r"C:\dev\JinMod\art_src\reference\jin\actions\jn000_00.png"
im = Image.open(src).convert("RGBA")
w, h = im.size
a = im.getchannel("A").load()
seen = set(); comps = []
for y in range(h):
    for x in range(w):
        if (x, y) in seen or a[x, y] < 24:
            continue
        q = deque([(x, y)]); seen.add((x, y)); pts = []
        while q:
            cx, cy = q.popleft(); pts.append((cx, cy))
            for nx, ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and a[nx, ny] >= 24:
                    seen.add((nx, ny)); q.append((nx, ny))
        comps.append(pts)

comps.sort(key=len, reverse=True)
print("连通块数量:", len(comps))
for i, c in enumerate(comps[:6]):
    xs = [p[0] for p in c]; ys = [p[1] for p in c]
    print(f"  #{i} 面积={len(c)} x={min(xs)}~{max(xs)} y={min(ys)}~{max(ys)} 质心=({sum(xs)/len(c):.0f},{sum(ys)/len(c):.0f})")