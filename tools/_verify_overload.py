from PIL import Image
from collections import deque
import os

d = r"C:\dev\JinMod\JinMod\images\charui\anim"

def boots(im):
    bbox = im.getchannel("A").getbbox()
    if not bbox: return []
    h = bbox[3] - bbox[1]
    y0 = max(bbox[1], bbox[3] - int(h*0.30))
    w, hh = im.size
    a = im.getchannel("A").load()
    seen=set(); comps=[]
    for y in range(y0, bbox[3]):
        for x in range(bbox[0], bbox[2]):
            if (x,y) in seen or a[x,y] < 24: continue
            q=deque([(x,y)]); seen.add((x,y)); pts=[]
            while q:
                cx,cy=q.popleft(); pts.append((cx,cy))
                for nx,ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                    if y0<=ny<bbox[3] and bbox[0]<=nx<bbox[2] and (nx,ny) not in seen and a[nx,ny]>=24:
                        seen.add((nx,ny)); q.append((nx,ny))
            comps.append(pts)
    comps.sort(key=len, reverse=True)
    big = len(comps[0]) if comps else 0
    out=[]
    for c in comps:
        if len(c) < big*0.22: continue
        xs=[p[0] for p in c]; ys=[p[1] for p in c]
        wd=max(xs)-min(xs); ht=max(ys)-min(ys)
        if wd<10 or wd>ht*4: continue
        out.append(((min(xs)+max(xs))/2, max(ys)))
    out.sort()
    return out

print("镜像后，源图右脚变成「最左侧的靴子」，检查它是否稳定：")
for f in sorted(x for x in os.listdir(d) if x.startswith("overload_")):
    im = Image.open(os.path.join(d,f)).convert("RGBA")
    bs = boots(im)
    left = bs[0] if bs else None
    print(f"  {f}: 最左靴 x={None if not left else round(left[0],1)} 脚底={None if not left else left[1]}  全部={[(round(b[0]),b[1]) for b in bs]}")