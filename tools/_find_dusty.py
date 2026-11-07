p = r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll"
d = open(p, "rb").read()
for needle in (b"DUSTY_TOME", b"DustyTome", b"dusty_tome"):
    print(needle, d.count(needle))