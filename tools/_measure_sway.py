from PIL import Image
import os
d = r"C:\dev\JinMod\JinMod\images\charui\anim"
for tag in ("idle", "glove"):
    frames = sorted(f for f in os.listdir(d) if f.startswith(tag))
    print(f"\n=== {tag} ({len(frames)} 帧, 画布 {Image.open(os.path.join(d,frames[0])).size}) ===")
    centers, foots, tops = [], [], []
    for f in frames:
        im = Image.open(os.path.join(d, f)).convert("RGBA")
        bb = im.getchannel("A").getbbox()
        centers.append((bb[0]+bb[2])/2)
        tops.append(bb[3])
        # 脚部（底部 10%）
        h = bb[3]-bb[1]
        y0 = int(bb[3]-h*0.10)
        a = im.getchannel("A").load()
        xs = [x for y in range(y0,bb[3]) for x in range(bb[0],bb[2]) if a[x,y]>24]
        foots.append((min(xs)+max(xs))/2 if xs else 0)
    print("  身体包围盒中心x:", [round(c,1) for c in centers])
    print("  脚部中心x      :", [round(c,1) for c in foots])
    print(f"  身体中心摆幅 {max(centers)-min(centers):.1f}px, 脚部摆幅 {max(foots)-min(foots):.1f}px")
    print(f"  底边y: {min(tops)}~{max(tops)}")