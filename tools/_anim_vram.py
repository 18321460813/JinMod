import glob, os
from PIL import Image

anim = r"C:\dev\JinMod\JinMod\images\charui\anim"
total_px = 0
per_group = {}
for p in glob.glob(os.path.join(anim, "*.png")):
    name = os.path.basename(p).rsplit("_", 1)[0]
    size = Image.open(p).size
    per_group.setdefault(name, [0, size])
    per_group[name][0] += 1
    total_px += size[0] * size[1]

print("=== 各组帧数与画布 ===")
for k, (n, size) in sorted(per_group.items(), key=lambda x: -x[1][0]*x[1][1][0]*x[1][1][1]):
    mb = n * size[0] * size[1] * 4 / 1024 / 1024
    print(f"  {k:22} {n:3} 帧  {size[0]}x{size[1]}  → 显存约 {mb:6.1f} MB")

print(f"\n总计 {sum(v[0] for v in per_group.values())} 帧，解压后显存约 {total_px*4/1024/1024:.0f} MB")