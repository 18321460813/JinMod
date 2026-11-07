import io, json, re
p = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
lines = io.open(p, encoding="utf-8").read().split("\n")
for i, l in enumerate(lines):
    if "overload" in l:
        print(i, repr(l))