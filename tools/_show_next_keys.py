import re
PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
ANCHOR = 0x75810f33
with open(PCK, "rb") as fh:
    fh.seek(ANCHOR - 1500000)
    txt = fh.read(3000000).decode("utf-8", "ignore")

# 简体块内（简单过滤：含中文的 .next）
pat = re.compile(r'"(DARV\.talk\.(?:IRONCLAD|SILENT)\.\d+-\d+\.next)"\s*:\s*"([^"]*)"')
seen = 0
for m in pat.finditer(txt):
    v = m.group(2)
    if re.search(r"[\u4e00-\u9fff]", v):
        print(f"  {m.group(1)} = {v}")
        seen += 1
        if seen > 10:
            break