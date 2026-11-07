from PIL import Image
p = r"C:\dev\JinMod\JinMod\images\charui\character_icon_char_name.png"
im = Image.open(p).convert("RGBA")
w,h = im.size
print(p, im.size)
print("四角像素:", [im.getpixel(c) for c in [(0,0),(w-1,0),(0,h-1),(w-1,h-1)]])