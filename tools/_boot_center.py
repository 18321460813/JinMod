from PIL import Image
import os
from collections import deque

d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def strip_components(im, rows_ratio=0.05):
    w, h = im.size
    a = im.getchannel("A").load()
    y0 = int(h * (1 - rows_ratio))
    seen = set(); comps = []
    for y in range(y0, h):
        for x in range(w):
            if (x, y) in seen or a[x, y] < 24:
                continue
            q = deque([(x, y)]); seen.add((x, y)); pts = []
            while q:
                cx, cy = q.popleft(); pts.append((cx, cy))
                for nx, ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                    if y0 <= ny < h and 0 <= nx < w and (nx,ny) not in seen and a[nx,ny] >= 24:
                        seen.add((nx,ny)); q.append((nx,ny))
            comps.append(pts)
    return comps

for tag in ("idle", "glove"):
    frames = sorted(f for f in os.listdir(d) if f.startswith(tag))
    print(f"\n=== {tag} ===")
    for f in frames:
        im = Image.open(os.path.join(d,f)).convert("RGBA")
        comps = sorted(strip_components(im), key=len, reverse=True)
        # 取最宽的两个块（两只靴子）
        def width(c): 
            xs=[p[0] for p in c]; return max(xs)-min(xs)
        comps = [c for c in comps if len(c) > 30]
        comps.sort(key=width, reverse=True)
        if len(comps) >= 2:
            xs = [p[0] for c in comps[:2] for p in c]
            center = (min(xs)+max(xs))/2
        else:
            xs = [p[0] for c in comps for p in c]
            center = (min(xs)+max(xs))/2 if xs else -1
        print(f"  {f:12} 靴子中心 x={center:6.1f}  (画布中心 {im.width/2:.1f})  偏移 {center-im.width/2:+.1f}")