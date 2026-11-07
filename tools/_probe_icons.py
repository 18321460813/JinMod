from PIL import Image
import os
base = r"C:\dev\JinMod\JinMod\images\charui"
for n in ["character_icon_char_name.png","char_select_char_name.png","char_select_char_name_locked.png","map_marker_char_name.png"]:
    p = os.path.join(base, n)
    im = Image.open(p)
    print(f"{n:38} {im.size} {im.mode}")
print()
src = r"C:\Users\冯四友\Desktop\本本主义图片素材\jin-head.png"
im = Image.open(src)
print(f"源图: {im.size} {im.mode}")