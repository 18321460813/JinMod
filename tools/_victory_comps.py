import glob, os
from PIL import Image
from collections import deque

SRC = r"C:\dev\JinMod\art_src\reference\jin\actions"

def comps(path):
    im = Image.open(path).convert("RGBA")
    w, h = im.size
    a = im.getchannel("A").load()
    seen = set(); out = []
    for y in range(h):
        for x in range(w):
            if (x, y) in seen or a[x, y] < 24: continue
            q = deque([(x, y)]); seen.add((x, y)); pts = []
            while q:
                cx, cy = q.popleft(); pts.append((cx, cy))
                for nx, ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                    if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and a[nx, ny] >= 24:
                        seen.add((nx, ny)); q.append((nx, ny))
            out.append(pts)
    out.sort(key=len, reverse=True)
    return im.size, out

for p in sorted(glob.glob(os.path.join(SRC, "jn610_*.png"))):
    size, cs = comps(p)
    print(f"{os.path.basename(p)} {size} 连通块={len(cs)}")
    for i, c in enumerate(cs[:4]):
        xs=[q[0] for q in c]; ys=[q[1] for q in c]
        print(f"    #{i} 面积={len(c):6d} x={min(xs)}~{max(xs)} y={min(ys)}~{max(ys)}")