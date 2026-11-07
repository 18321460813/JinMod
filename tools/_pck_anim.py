import re
src = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\JinMod.pck"
d = open(src, "rb").read()

expect = []
for tag, n in (("idle",10),("glove",10),("guard",6),("crouch",6),("hit",6)):
    for i in range(n):
        expect.append(f"{tag}_{i:02d}.png")

found, missing = [], []
for name in expect:
    if name.encode() in d:
        found.append(name)
    else:
        missing.append(name)

print("期望帧数:", len(expect))
print("pck 中找到:", len(found))
print("缺失:", missing)

# 也看看有没有被写成别的形式
for kw in (b"idle_00", b"hit_05", b"crouch_05"):
    print(kw, "出现", d.count(kw), "次")