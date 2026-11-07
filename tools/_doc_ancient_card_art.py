#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""在卡面图片规格.md 里补上「先古卡」的规格说明。"""
import io

P = r"C:\dev\JinMod\docs\卡面图片规格.md"
text = io.open(P, encoding="utf-8").read()

SECTION = """
## 先古卡（Ancient 稀有度）专用规格

先古卡在游戏里用的**不是**普通的立绘节点，而是另一套满版布局。从游戏场景文件
（`SlayTheSpire2.pck` 里的 `NCard` 场景）读出的真实节点尺寸：

| 节点 | 尺寸 | 宽高比 | 拉伸模式 |
|---|---|---|---|
| `Portrait`（普通卡） | 250 × 190 | 1.316（25:19） | 保持比例 |
| `AncientPortrait`（先古卡） | 598 × 842 | **0.710（约 19:27）** | **直接拉伸填满** |

`AncientPortrait` 没有设置保持比例，所以**图片比例不对就会被强行拉变形**。
把 25:19 的图放进去，竖向会被拉长约 **85%**。

### 先古卡应该用这两个尺寸

| 用途 | 文件夹 | 尺寸 | 宽高比 |
|---|---|---|---|
| 小图 | `card_portraits\\` | **250 × 350** | 0.714 |
| 大图 | `card_portraits\\big\\` | **606 × 852** | 0.711 |

> 这两个尺寸来自 `JinModCard.cs` 里的官方注释（"Smaller variant of fullart: 250x350"、
> "Full art: 606x852"），和游戏里 `AncientPortrait` 的 598×842（0.710）完全吻合。

### 当前哪些卡是先古卡

| 卡牌 | 中文名 | 说明 |
|---|---|---|
| `damage_correction` | 伤害修正 | 只能通过「尘封魔典」获得 |

### 制作要点

- 画面主体**上下留白多一些**，先古边框比普通卡厚，且底部有横幅与文字区
- 不要贴边，四周留 8%~10%
- 文件路径、文件名和普通卡完全一样，只是**尺寸不同**

---
"""

anchor = "## 四、换图流程"
assert anchor in text, "找不到插入位置"
if "先古卡（Ancient 稀有度）专用规格" not in text:
    text = text.replace(anchor, SECTION.strip() + "\n\n" + anchor, 1)
    io.open(P, "w", encoding="utf-8", newline="\n").write(text)
    print("卡面图片规格.md：已加入先古卡规格")
else:
    print("已存在，跳过")

# 对照表里给伤害修正标注是先古
P2 = r"C:\dev\JinMod\docs\卡牌中英对照.md"
t2 = io.open(P2, encoding="utf-8").read()
old = "| 伤害修正 | Damage Correction | `JINMOD-DAMAGE_CORRECTION` | `damage_correction.png` | ✅ 卡池中 |"
new = "| 伤害修正 | Damage Correction | `JINMOD-DAMAGE_CORRECTION` | `damage_correction.png` | ✅ 先古卡（250×350 / 606×852） |"
if old in t2:
    t2 = t2.replace(old, new)
    io.open(P2, "w", encoding="utf-8", newline="\n").write(t2)
    print("卡牌中英对照.md：伤害修正已标注为先古卡")
else:
    print("对照表未匹配到该行（可能已改），请手动确认")
