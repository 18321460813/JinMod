import re
p = r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll"
d = open(p, "rb").read()
names = set(x.decode() for x in re.findall(rb"[A-Za-z][A-Za-z0-9_]{3,40}", d))
cands = sorted(n for n in names if ("XCost" in n or n.startswith("XCost") or "CostX" in n or n == "XValue"))
print("X 费相关标识符:", cands[:20])