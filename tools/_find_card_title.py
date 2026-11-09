import re
PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
ANCHOR = 0x75810f33
with open(PCK, "rb") as fh:
    fh.seek(ANCHOR - 1500000)
    txt = fh.read(3000000).decode("utf-8", "ignore")

for m in re.finditer(r'"([A-Za-z_0-9]+)\.title"\s*:\s*"([^"]*)"', txt):
    if "如此甚好" in m.group(2) or "甚好" in m.group(2):
        print(f'  key={m.group(1)}  title={m.group(2)}')