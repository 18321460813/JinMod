import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()
src = src.replace('            if tag in ("idle", "glove"):\n                w_c, h_c = canvas.size',
                  '            if True:\n                w_c, h_c = canvas.size')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("gate:", 'if True:\n                w_c, h_c' in src)