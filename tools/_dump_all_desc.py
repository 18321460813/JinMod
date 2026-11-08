import io, json, re
p = r"C:\dev\JinMod\JinMod\localization\zhs\cards.json"
d = json.loads(io.open(p, encoding="utf-8").read())
for k in sorted(d):
    if k.endswith(".description"):
        cid = k.replace("JINMOD-","").replace(".description","")
        print(f"[{cid}] {d[k]}")