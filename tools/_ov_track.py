import io
p = r"C:\dev\JinMod\tools\make_overload_frames.py"
src = io.open(p, encoding="utf-8").read()

# right_foot 改为返回所有候选
src = src.replace("    return max(boots, key=lambda t: t[0])      # 最右 → 源图右侧那只脚",
                  "    boots.sort(key=lambda t: t[0])\n    return boots")

# 主循环：先用第 0 帧最右靴子，然后逐帧跟踪最近的候选
old = """    for i, p in enumerate(files):
        im = trim(clean(Image.open(p).convert("RGBA")))
        foot = right_foot(im)"""
new = """    prev_x = None
    for i, p in enumerate(files):
        im = trim(clean(Image.open(p).convert("RGBA")))
        cands = right_foot(im)
        if not cands:
            foot = None
        elif prev_x is None:
            foot = cands[-1]                      # 第一帧取最右
            prev_x = foot[0]
        else:
            foot = min(cands, key=lambda t: abs(t[0] - prev_x))   # 之后跟踪同一只脚
            prev_x = foot[0]"""
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("temporal tracking added")