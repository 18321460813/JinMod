import re
p = r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll"
d = open(p,'rb').read()
names = set(re.findall(rb"[A-Za-z][A-Za-z0-9_]{2,40}", d))
s = {n.decode() for n in names}
cands = sorted(x for x in s if x.lower() in ("attack","attackheavy","attacklight","attack1","attack2","cast","hurt","hit","idle","die","dead","victory","revive","block","guard"))
print("可能是动画名的标识符:", cands)
print()
print("含 Attack 的标识符:", sorted(x for x in s if "Attack" in x)[:30])