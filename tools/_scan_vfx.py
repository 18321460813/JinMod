import re

BL = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\BaseLib\BaseLib.dll"
STS = r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll"

for label, p in (("BaseLib", BL), ("sts2", STS)):
    d = open(p, "rb").read()
    names = {x.decode() for x in re.findall(rb"[A-Za-z][A-Za-z0-9_]{3,45}", d)}
    vfx = sorted(n for n in names if "Vfx" in n or "VFX" in n)
    print(f"=== {label}: 含 Vfx 的标识符 {len(vfx)} 个 ===")
    for n in vfx[:35]:
        print("  ", n)
    print()