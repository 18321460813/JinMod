from PIL import Image
import os, sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from make_idle_frames import boots_bottom

d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle","glove","guard","crouch","hit"):
    files = sorted(f for f in os.listdir(d) if f.startswith(tag+"_"))
    ys = [boots_bottom(Image.open(os.path.join(d,f)).convert("RGBA")) for f in files]
    print(f"{tag:7} 靴底 y={ys} 摆幅 {max(ys)-min(ys)}")