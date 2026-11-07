import io
p = r"C:\dev\JinMod\tools\extract_all_ancient_dialogues.py"
src = io.open(p, encoding="utf-8").read()

old = """# 先取各存在的名字
titles = {}
for m in re.finditer(r'"([A-Z_0-9]+)\\.title"\\s*:\\s*"([^"]*)"', txt):
    if m.group(1) in NPCS:
        titles[m.group(1)] = m.group(2)"""

new = """# 先取各存在的名字（窗口里可能混入繁体块，优先选简体写法）
TRAD = "達諾歐爾庫築茲彿衛聖聽與為個來後點們這時會說話"
titles = {}
for m in re.finditer(r'"([A-Z_0-9]+)\\.title"\\s*:\\s*"([^"]*)"', txt):
    npc, name = m.group(1), m.group(2)
    if npc not in NPCS:
        continue
    trad = sum(name.count(c) for c in TRAD)
    prev = titles.get(npc)
    if prev is None or trad < prev[0]:
        titles[npc] = (trad, name)
titles = {k: v[1] for k, v in titles.items()}"""

assert old in src, "未匹配"
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("已修正标题选取逻辑")