import sys, os, glob
sys.path.insert(0, r"C:\dev\JinMod\tools")
from PIL import Image
from collections import deque
import make_overload_frames as M

p = r"C:\dev\JinMod\art_src\reference\jin\actions\jn333_00.png"
im = M.trim(M.clean(Image.open(p).convert("RGBA")))
print("尺寸", im.size, "内容", im.getchannel("A").getbbox())

bbox = im.getchannel("A").getbbox()
h = bbox[3]-bbox[1]
y0 = max(bbox[1], bbox[3]-int(h*0.30))
w, hh = im.size
a = im.getchannel("A").load()
seen=set(); comps=[]
for y in range(y0, bbox[3]):
    for x in range(bbox[0], bbox[2]):
        if (x,y) in seen or a[x,y]<24: continue
        q=deque([(x,y)]); seen.add((x,y)); pts=[]
        while q:
            cx,cy=q.popleft(); pts.append((cx,cy))
            for nx,ny in ((cx+1,cy),(cx-1,cy),(cx,cy+1),(cx,cy-1)):
                if y0<=ny<bbox[3] and bbox[0]<=nx<bbox[2] and (nx,ny) not in seen and a[nx,ny]>=24:
                    seen.add((nx,ny)); q.append((nx,ny))
        comps.append(pts)
comps.sort(key=len, reverse=True)
print("底部区域连通块:")
for i,c in enumerate(comps[:5]):
    xs=[q[0] for q in c]; ys=[q[1] for q in c]
    print(f"  #{i} 面积={len(c)} x={min(xs)}~{max(xs)} y={min(ys)}~{max(ys)} 宽={max(xs)-min(xs)}")