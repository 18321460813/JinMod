from PIL import Image
import os, sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
import make_idle_frames as M

d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle", "glove"):
    files = sorted(f for f in os.listdir(d) if f.startswith(tag))
    ims = [Image.open(os.path.join(d,f)).convert("RGBA") for f in files]
    ref = M.strip_mask(ims[0], 0.15)
    shifts = [M.best_shift(ref, M.strip_mask(im, 0.15), 60) for im in ims]
    print(f"{tag} 生成帧之间的残余位移: {shifts}")