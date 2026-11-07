from PIL import Image
import os
d = r"C:\dev\JinMod\art_src\reference\_vid2"
files = sorted(f for f in os.listdir(d) if f.endswith(".png"))

def analyze(p):
    im = Image.open(p).convert("RGB")
    w, h = im.size
    px = im.load()
    # 血条：红色横向长条
    best_row, best_cnt = 0, 0
    for y in range(int(h*0.45), int(h*0.75)):
        cnt = sum(1 for x in range(0, int(w*0.4), 3) if px[x,y][0] > 120 and px[x,y][1] < 70 and px[x,y][2] < 70)
        if cnt > best_cnt:
            best_cnt, best_row = cnt, y
    red_xs = [x for x in range(0, int(w*0.4)) if px[x,best_row][0] > 120 and px[x,best_row][1] < 70 and px[x,best_row][2] < 70]
    bar_c = (min(red_xs)+max(red_xs))/2 if red_xs else -1
    # 靴子：下半身蓝色
    blue_xs = []
    for y in range(best_row-160, best_row):
        for x in range(0, int(w*0.4), 2):
            r,g,b = px[x,y]
            if b > 90 and b > r + 40 and b > g + 30:
                blue_xs.append(x)
    boot_c = (min(blue_xs)+max(blue_xs))/2 if blue_xs else -1
    return bar_c, boot_c

series = []
for f in files:
    bar, boot = analyze(os.path.join(d,f))
    if bar > 0 and boot > 0:
        series.append(boot - bar)

print("帧数(有效):", len(series))
print("相对血条偏移:", [round(s,1) for s in series[:30]])
print(f"min={min(series):.1f} max={max(series):.1f} 摆幅={max(series)-min(series):.1f}px")