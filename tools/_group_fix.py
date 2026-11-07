import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

old = """            # 二次校正：在最终画布上再量一次脚掌中心，整数像素对齐
            if tag in ("idle", "glove"):"""
new = """            # 二次校正：在最终画布上再量一次脚掌中心，整数像素对齐
            if True:"""
assert old in src
src = src.replace(old, new)

# 单次动作：用「本动作首帧」算出的同一个修正量，整段一起平移（保留动作内部位移）
old2 = """                if cur is not None:
                    fix = int(round(ref_canvas_sole - cur))
                    if fix != 0:"""
new2 = """                if cur is not None:
                    if tag in ("idle", "glove"):
                        fix = int(round(ref_canvas_sole - cur))
                    else:
                        if i == 0:
                            group_fix[tag] = int(round(ref_canvas_sole - cur))
                        fix = group_fix.get(tag, 0)
                    if fix != 0:"""
assert old2 in src
src = src.replace(old2, new2)

old3 = """    offsets = {}
    for tag, loop, pairs in placed:"""
new3 = """    group_fix = {}

    offsets = {}
    for tag, loop, pairs in placed:"""
assert old3 in src
src = src.replace(old3, new3)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("one-shot group alignment added")