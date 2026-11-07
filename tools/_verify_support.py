import sys, os
from PIL import Image
sys.path.insert(0, r"C:\dev\JinMod\tools")
from make_idle_frames import boot_anchor

d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle","glove","guard","crouch","hit"):
    files = sorted(f for f in os.listdir(d) if f.startswith(tag+"_"))
    if not files: continue
    xs, ys = [], []
    for f in files:
        a = boot_anchor(Image.open(os.path.join(d,f)).convert("RGBA"))
        if a: xs.append(round(a[0],1)); ys.append(round(a[1],1))
    print(f"{tag:7} 支撑脚 x={xs}")
    print(f"        摆幅 x={max(xs)-min(xs):.1f}px  脚底 y 摆幅={max(ys)-min(ys):.1f}px")