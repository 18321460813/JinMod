import io
# 1) 生成器：输出前把画面水平镜像（烤进图片）
p = r"C:\dev\JinMod\tools\make_anim_frames.py"
src = io.open(p, encoding="utf-8").read()
old = "            canvas.save(os.path.join(OUT, f\"{tag}_{i:02d}.png\"))"
new = "            canvas = canvas.transpose(Image.FLIP_LEFT_RIGHT)\n            canvas.save(os.path.join(OUT, f\"{tag}_{i:02d}.png\"))"
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("generator mirrors frames")

# 2) 运行时不翻转
p2 = r"C:\dev\JinMod\JinModCode\Visuals\JinVisualSettings.cs"
src = io.open(p2, encoding="utf-8").read()
src = src.replace("public bool FlipHorizontal { get; set; } = true;",
                  "public bool FlipHorizontal { get; set; } = false;")
io.open(p2, "w", encoding="utf-8", newline="").write(src)
print("default FlipHorizontal = false")

# 3) 配置文件同步
p3 = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
src = io.open(p3, encoding="utf-8").read()
src = src.replace('"FlipHorizontal": true', '"FlipHorizontal": false')
io.open(p3, "w", encoding="utf-8", newline="").write(src)
print("visuals.json updated")