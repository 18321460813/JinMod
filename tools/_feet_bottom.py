import io
p = r"C:\dev\JinMod\tools\make_idle_frames.py"
src = io.open(p, encoding="utf-8").read()

# 竖直方向改为对齐「靴子底部」而不是整个内容底部（剑垂得比武靴低）
helper = '''
def boots_bottom(im):
    """返回靴子底部的 y（去掉剑尖/飘带那种细长下垂部分）。"""
    w, h = im.size
    a = im.getchannel("A").load()
    counts = []
    for y in range(h):
        counts.append(sum(1 for x in range(w) if a[x, y] > 24))
    if not counts:
        return None
    peak = max(counts)
    if peak == 0:
        return None
    thresh = max(6, int(peak * 0.35))
    for y in range(h - 1, -1, -1):
        if counts[y] >= thresh:
            return y
    return None

'''
if "def boots_bottom" not in src:
    src = src.replace("def load(prefix):", helper + "def load(prefix):")

# 渲染时用靴底对齐
src = src.replace(
    "            y = int(round(canvas_h - (b[3] + dy) * scale))",
    "            feet = boots_bottom(im) or b[3]\n            y = int(round(canvas_h - (feet + dy) * scale))")
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("vertical anchor -> boots bottom")