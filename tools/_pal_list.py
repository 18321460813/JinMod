import sys
sys.path.insert(0, r"C:\dev\JinMod\tools")
from hip_sprite_extract import iter_hpl
pals = iter_hpl(r"D:\Steam\steamapps\common\BlazBlue Centralfiction\data\Char\char_jn_pal.pac")
names = sorted(pals)
print("总数:", len(names))
print("前 30:", names[:30])
print("含 ef 的:", [n for n in names if 'ef' in n][:10])