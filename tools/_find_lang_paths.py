import re
PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
d = open(PCK, "rb").read(400 * 1024 * 1024)  # 先扫前 400MB
pats = [rb"localization/zhs", rb"localize/zhs", rb"/zhs/", rb"zhs\.json", rb"THE_ARCHITECT.CONTINUE"]
for p in pats:
    idx = [m.start() for m in re.finditer(re.escape(p), d)][:5]
    print(p, len(idx), [hex(i) for i in idx])