#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""整理先古之民对话：先定位简体中文语言块，再在块内提取。"""
import re
from collections import defaultdict

PCK = r"D:\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck"
ANCHOR = 0x75810f33
SPAN_BACK = 4 * 1024 * 1024
SPAN_FWD = 4 * 1024 * 1024

CHAR_NAME = {
    "IRONCLAD": "铁甲战士",
    "SILENT": "静默猎手",
    "DEFECT": "故障机器人",
    "NECROBINDER": "亡灵契约师",
    "REGENT": "储君",
    "ANY": "通用（任何角色）",
}
NPCS = ["DARV", "NEOW", "NONUPEIPE", "OROBAS", "PAEL", "TANX", "TEZCATARA", "VAKUU", "THE_ARCHITECT"]

TRAD = set("達諾歐爾庫築茲衛聖聽與為個來後點們這時會說話寶劍難麼開啟裝讓給還過從對將無產傷術體發樣種應該"
           "鐵戰士獵手機亡靈契約師儲君建築師弗涅奧佩普洛巴斯坦克特卡塔拉瓦庫惡魔毀滅們牠祂")

SIMP = set("达诺欧尔库兹卫圣听与为个来后点们这时会说话宝剑难么开启装让给还过从对将无产伤术体发样种应该"
           "铁战士猎手机亡灵契约师储君建筑师弗涅奥佩普洛巴斯坦克特卡塔拉瓦库恶魔毁灭它们")

CJK = re.compile(r"[\u4e00-\u9fff]")


def is_zh_simplified(s: str) -> bool:
    cjk = len(CJK.findall(s))
    if cjk < 200:
        return False
    trad = sum(1 for c in s if c in TRAD)
    simp = sum(1 for c in s if c in SIMP)
    return simp > 5 and simp > trad * 2


# 1) 从磁盘读出区间
start = max(0, ANCHOR - SPAN_BACK)
with open(PCK, "rb") as fh:
    fh.seek(start)
    raw = fh.read(SPAN_BACK + SPAN_FWD)

# 2) 以 64KB 分块，找简体中文块的范围
BLK = 65536
zh_blocks = []
for i in range(0, len(raw) - BLK, BLK):
    try:
        piece = raw[i:i + BLK].decode("utf-8", "ignore")
    except Exception:
        continue
    if is_zh_simplified(piece):
        zh_blocks.append(i)

if not zh_blocks:
    raise SystemExit("没找到简体中文块")

# 合并连续块
runs = []
cur = [zh_blocks[0], zh_blocks[0]]
for b in zh_blocks[1:]:
    if b - cur[1] <= BLK:
        cur[1] = b
    else:
        runs.append(tuple(cur))
        cur = [b, b]
runs.append(tuple(cur))
runs.sort(key=lambda r: r[1] - r[0], reverse=True)
lo, hi = runs[0][0], runs[0][1] + BLK

print(f"简体中文块范围（相对）：{lo:#x} ~ {hi:#x}，大小 {hi - lo:,} 字节")
# 只保留包含 ANCHOR 的那段
anchor_rel = ANCHOR - start
if not (lo <= anchor_rel <= hi):
    print("警告：锚点不在选中的块里，改用包含锚点的段")
    for r in runs:
        if r[0] <= anchor_rel <= r[1] + BLK:
            lo, hi = r[0], r[1] + BLK
            break

txt = raw[lo:hi].decode("utf-8", "ignore")

# 3) 在块内提取
titles = {}
for m in re.finditer(r'"([A-Z_0-9]+)\.title"\s*:\s*"([^"]*)"', txt):
    if m.group(1) in NPCS and CJK.search(m.group(2)):
        titles[m.group(1)] = m.group(2)

PAIR = re.compile(
    r'"([A-Z_0-9]+)\.talk\.([A-Za-z_0-9]+)\.(\d+)-(\d+)r?\.(ancient|char|next)"\s*:\s*"((?:[^"\\]|\\.)*)"')

data = defaultdict(lambda: defaultdict(lambda: defaultdict(lambda: defaultdict(dict))))
n = 0
for m in PAIR.finditer(txt):
    npc, who, g, l, kind, val = m.group(1), m.group(2), int(m.group(3)), int(m.group(4)), m.group(5), m.group(6)
    if npc not in NPCS:
        continue
    data[npc][who][g][l][kind] = val
    n += 1

print(f"提取 {n} 条；名字：{ {k: titles.get(k, '?') for k in NPCS if k in data} }")

lines = ["# 先古之民 × 角色 对话全集", "",
         "来源：游戏简体中文数据（`<存在>.talk.<角色>.<组>-<行>.<ancient|char>`）。", ""]
summary = []
for npc in NPCS:
    if npc not in data:
        continue
    zh = titles.get(npc, npc)
    counts = {who: len(gs) for who, gs in data[npc].items()}
    summary.append((zh, npc, counts))
    lines.append(f"\n# {zh}（`{npc}`）")
    lines.append("")

    who_order = [w for w in ("ANY",) if w in data[npc]]
    who_order += [w for w in ("IRONCLAD", "SILENT", "DEFECT", "NECROBINDER", "REGENT") if w in data[npc]]
    who_order += [w for w in sorted(data[npc]) if w not in who_order]

    for who in who_order:
        label = CHAR_NAME.get(who, who)
        lines.append(f"\n## {label}（{counts[who]} 组）")
        lines.append("")
        for g in sorted(data[npc][who]):
            lines.append(f"\n### 第 {g + 1} 组")
            lines.append("")
            for l in sorted(data[npc][who][g]):
                item = data[npc][who][g][l]
                if "ancient" in item:
                    lines.append(f"**{zh}**：{item['ancient']}")
                    lines.append("")
                if "char" in item:
                    lines.append(f"**{label}**：{item['char']}")
                    lines.append("")

open(r"C:\dev\JinMod\docs\先古之民对话全集.md", "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print("\n=== 汇总 ===")
for zh, npc, counts in summary:
    print(f"{zh:7}（{npc:13}）共 {sum(counts.values())} 组")
print("\n已写入 docs\\先古之民对话全集.md")
