from PIL import Image
import os
d = r"C:\dev\JinMod\art_src\reference\_vid"
files = sorted(f for f in os.listdir(d) if f.endswith(".png"))
print("帧数:", len(files))
series = []
for f in files:
    im = Image.open(os.path.join(d, f)).convert("RGB")
    w, h = im.size
    # 只看上半部分（避开血条），找彩色像素（角色有蓝金红，地面是灰暗）
    px = im.load()
    sx = n = 0
    for y in range(0, int(h*0.72), 2):
        for x in range(0, w, 2):
            r, g, b = px[x, y]
            mx, mn = max(r,g,b), min(r,g,b)
            if mx > 70 and (mx - mn) > 45:
                sx += x; n += 1
    series.append(sx/n if n else -1)
valid = [s for s in series if s > 0]
print(f"质心 x: min={min(valid):.1f} max={max(valid):.1f} 摆幅={max(valid)-min(valid):.1f}px")
print("前 40 帧:", [round(s,1) for s in series[:40]])