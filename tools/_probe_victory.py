import glob, os
from PIL import Image
from collections import deque

SRC = r"C:\dev\JinMod\art_src\reference\jin\actions"
files = sorted(glob.glob(os.path.join(SRC, "jn610_*.png")))
print("胜利动作帧数:", len(files))
for p in files:
    im = Image.open(p).convert("RGBA")
    bb = im.getchannel("A").getbbox()
    print(f"  {os.path.basename(p)}: {im.size} 内容 {bb}")

# 看看有哪些零碎块
p = files[7] if len(files) > 7 else files[0]
im = Image.open(p).convert("RGBA")
w, h = im.size
a = im.getchannel("A").load()
seen = set(); comps = []
for y in range(h):
    for x in range(w):
        if (x, y) in seen or a[x, y] < 24: continue
        q = deque([(x, y)]); seen.add((x, y)); pts = []
        while q:
            cx, cy = q.popleft(); pts.append((cx, cy))
            for nx, ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                if 0 <= nx < w and 0 <= ny < h and (nx, ny) not in seen and a[nx, ny] >= 24:
                    seen.add((nx, ny)); q.append((nx, ny))
        comps.append(pts)
comps.sort(key=len, reverse=True)
print(f"\n{os.path.basename(p)} 连通块 {len(comps)} 个：")
for i, c in enumerate(comps[:6]):
    xs=[q[0] for q in c]; ys=[q[1] for q in c]
    print(f"  #{i} 面积={len(c)} x={min(xs)}~{max(xs)} y={min(ys)}~{max(ys)}")