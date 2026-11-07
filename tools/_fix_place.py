import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

a = """            boxes.append((b[0], b[1], b[2], b[3]))"""
b = """            boxes.append((b[0] + dx, b[1] + dy, b[2] + dx, b[3] + dy))"""
assert a in src
src = src.replace(a, b)

a2 = """            x = int(round((b[0] - minx) * scale))
            y = int(round(canvas_h - b[3] * scale))"""
b2 = """            x = int(round((b[0] + dx - minx) * scale))
            y = int(round(canvas_h - (b[3] + dy) * scale))"""
assert a2 in src
src = src.replace(a2, b2)

# 偏移后的中心也要带上 dx
src = src.replace("centers.append((b[0] + b[2]) / 2)",
                  "centers.append((b[0] + b[2]) / 2 + dx)")

io.open(p, "w", encoding="utf-8", newline="").write(src)
print("placement fixed")