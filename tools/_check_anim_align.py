from PIL import Image
import os, glob

anim = r"C:\dev\JinMod\JinMod\images\charui\anim"

def bbox(path):
    im = Image.open(path).convert("RGBA")
    a = im.getchannel("A")
    return im.size, a.getbbox()

groups = {
    "idle": sorted(glob.glob(os.path.join(anim, "idle_*.png")))[:3],
    "attack": sorted(glob.glob(os.path.join(anim, "attack_*.png")))[:3],
    "ice_fang_blade": sorted(glob.glob(os.path.join(anim, "ice_fang_blade_[0-9]*.png")))[:3],
    "ice_fang_blade_od": sorted(glob.glob(os.path.join(anim, "ice_fang_blade_od_*.png")))[:3],
}

for name, files in groups.items():
    print(f"=== {name} ===")
    for f in files:
        size, bb = bbox(f)
        if bb:
            left, top, right, bottom = bb
            print(f"  {os.path.basename(f):28} 画布={size}  内容底部={bottom} (距底 {size[1]-bottom}px)  顶部={top}  高={bottom-top}")
        else:
            print(f"  {os.path.basename(f):28} 空白")