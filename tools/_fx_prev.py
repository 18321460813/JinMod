from PIL import Image, ImageChops
import sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png

g = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
pals = iter_hpl(g + r"\char_jn_pal.pac")
ext = pals.get("jn00_00.hpl")
data = open(g + r"\char_jn_img.pac", "rb").read()
entries = list(iter_fpac(unwrap(data)))
img = hip_to_png(entries[1104][1], ext)
print("特效帧:", entries[1104][0], img.size)

dark = Image.new("RGB", img.size, (10, 12, 24))
top = Image.alpha_composite(dark.convert("RGBA"), img)
add = ImageChops.add(dark, top.convert("RGB"))
add.save(r"C:\dev\JinMod\art_src\reference\_fx_preview.png")
print("加法混合预览已生成")