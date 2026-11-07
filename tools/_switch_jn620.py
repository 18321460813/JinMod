import io
p = r"C:\dev\JinMod\tools\make_death_frames.py"
src = io.open(p, encoding="utf-8").read()
src = src.replace('PREFIX = "jn060"', 'PREFIX = "jn620"')
src = src.replace('"""生成「死亡」动作帧（jn060 的 13 帧）。', '"""生成「死亡」动作帧（jn620 的 9 帧：站立 → 跪倒）。')
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("生成器改为 jn620")