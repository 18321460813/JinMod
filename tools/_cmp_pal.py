import sys
from PIL import Image
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import unwrap, iter_fpac, iter_hpl, hip_to_png

g = r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char"
pals = iter_hpl(g + r"\char_jn_pal.pac")
ext = pals["jn00_00.hpl"]
entries = list(iter_fpac(unwrap(open(g + r"\char_jn_img.pac", "rb").read())))

for idx, label in [(1104, "jnef611_05"), (0, "jn000_00")]:
    name, blob = entries[idx]
    a = hip_to_png(blob, ext)          # 外部调色板
    b = hip_to_png(blob, None)         # 内嵌调色板
    for tag, im in (("ext", a), ("inline", b)):
        im.save(rf"C:\dev\JinMod\art_src\reference\_cmp_{label}_{tag}.png")
    print(f"{label}: ext={a.size} inline={b.size}")

# 并排对比
a = Image.open(r"C:\dev\JinMod\art_src\reference\_cmp_jnef611_05_ext.png").convert("RGBA")
b = Image.open(r"C:\dev\JinMod\art_src\reference\_cmp_jnef611_05_inline.png").convert("RGBA")
W, H = a.width + b.width + 20, max(a.height, b.height) + 20
sheet = Image.new("RGB", (W, H), (40, 40, 46))
sheet.paste(a, (10, 10), a)
sheet.paste(b, (a.width + 20, 10), b)
sheet.save(r"C:\dev\JinMod\art_src\reference\_cmp_fx.png")
print("对比图已生成")