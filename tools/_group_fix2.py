import io, re
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

if "group_fix = {}" not in src:
    src = src.replace("    offsets = {}", "    group_fix = {}\n    offsets = {}", 1)

if 'if tag in ("idle", "glove"):' in src and "group_fix[tag]" not in src:
    src = src.replace('''                if cur is not None:
                    fix = int(round(ref_canvas_sole - cur))''',
'''                if cur is not None:
                    if tag in ("idle", "glove"):
                        fix = int(round(ref_canvas_sole - cur))
                    else:
                        if i == 0:
                            group_fix[tag] = int(round(ref_canvas_sole - cur))
                        fix = group_fix.get(tag, 0)''')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("patched:", "group_fix" in src)