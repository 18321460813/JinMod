from PIL import Image, ImageChops
import os

src = r"C:\dev\JinMod\art_src\reference\jin\gallery\arcg_02jn_03.png"
dst = r"C:\dev\JinMod\JinMod\images\ui\char_select_bg_jinmod.png"
os.makedirs(os.path.dirname(dst), exist_ok=True)

im = Image.open(src).convert("RGB")
w, h = im.size
print(f"原图: {w}x{h}")

# 找到非黑区域（游戏 CG 常带黑边）
bg = Image.new("RGB", im.size, (0, 0, 0))
diff = ImageChops.difference(im, bg)
bbox = diff.getbbox()
print(f"非黑区域 bbox: {bbox}")
if bbox:
    im = im.crop(bbox)
    print(f"裁掉黑边后: {im.size}")

# 等比缩放到覆盖 1920x1080，再居中裁切
TW, TH = 1920, 1080
w, h = im.size
scale = max(TW / w, TH / h)
im = im.resize((int(w * scale + 0.5), int(h * scale + 0.5)), Image.LANCZOS)
w, h = im.size
left = (w - TW) // 2
top = (h - TH) // 2
im = im.crop((left, top, left + TW, top + TH))
im.save(dst, "PNG", optimize=True)
print(f"输出: {dst}  {im.size}  {os.path.getsize(dst)//1024} KB")