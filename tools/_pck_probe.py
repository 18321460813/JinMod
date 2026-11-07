p = r"C:\dev\JinMod\.godot\mono\temp\bin\Debug\JinMod.pck"
d = open(p,'rb').read()
print("pck size:", len(d))
print("包含 char_select_bg_jinmod:", d.count(b"char_select_bg_jinmod"))
print("包含 images/ui:", d.count(b"images/ui"))