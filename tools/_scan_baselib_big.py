import re
p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\BaseLib\BaseLib.dll"
d = open(p, "rb").read()
for n in (b"BigPortrait", b"BigCardImage", b"BigCardPortrait", b"big"):
    print(n.decode(), d.count(n))
names = set(x.decode() for x in re.findall(rb"[A-Za-z][A-Za-z0-9_]{4,40}", d))
print("含 Big 且含 Card/Portrait:", sorted(x for x in names if "Big" in x and ("Card" in x or "Portrait" in x))[:15])