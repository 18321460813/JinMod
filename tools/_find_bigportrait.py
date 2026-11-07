p = r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll"
d = open(p, "rb").read()
for n in (b"BigPortrait", b"big_portrait", b"CardLibrary"):
    print(n.decode(), d.count(n))