from PIL import Image
from collections import deque
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def comps(im):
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
    return out

for f in sorted(x for x in os.listdir(d) if x.startswith("victory_")):
    cs = comps(Image.open(os.path.join(d,f)).convert("RGBA"))
    extra = [len(c) for c in cs[1:]]
    print(f"{f}: 连通块 {len(cs)}，额外碎块面积 {extra}")