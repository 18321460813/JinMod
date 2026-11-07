import io
p = r"C:\dev\JinMod\tools\make_victory_frames.py"
src = io.open(p, encoding="utf-8").read()
old = """    keep = [q for c in comps
            if bx0 <= sum(t[0] for t in c)/len(c) <= bx1
            and by0 <= sum(t[1] for t in c)/len(c) <= by1
            for q in c]"""
new = """    keep = [q for c in comps
            if len(c) >= 60
            and bx0 <= sum(t[0] for t in c)/len(c) <= bx1
            and by0 <= sum(t[1] for t in c)/len(c) <= by1
            for q in c]"""
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("area filter added")