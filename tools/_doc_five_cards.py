#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""同步卡牌清单 / 中英对照 / 测试指令（新增 5 张牌）。"""
import io

# ---------- 1) 卡牌清单 ----------
P = r"C:\dev\JinMod\docs\卡牌清单.md"
text = io.open(P, encoding="utf-8").read()

repl = [
    # 罕见攻击
    ("| 雪华尘 | Xc | （空） | ⬜ |",
     "| 雪华尘 | Xc | 造成 2（3）点伤害，共 3X 次。若目标有冻结，每次伤害 +2 | ✅ |"),
    ("| 月下冰楼 | ? | （空） | ⬜ |",
     "| 月下冰楼 | 2c | 消耗；**超载**：造成 6 点伤害 3（4）次，每有一段伤害未被格挡给予 1 层冰寒。结束你的超载状态 | ✅ |"),
    # 稀有攻击
    ("| 冰翼月鸣 | ? | （空） | ⬜ |",
     "| 冰翼月鸣 | 1c | 保留；热气值50：造成 8（11）点伤害。本场战斗中对目标每累计施加过 1 层冰寒，额外造成 1 次伤害 | ✅ |"),
    # 罕见技能 → 稀有技能：快速取消从「罕见技能」挪到「稀有技能」
    ("| 快速取消 | ? | （空） | ⬜ |",
     "| 快速取消 | 0c | 消耗；热气值50：重置一名敌人冻结所需的冰寒阈值。升级：对全体敌人生效 | ✅ |"),
    # 稀有技能末尾追加连续变换
    ("| 炼狱冰夜 | 3c | 消耗；热气值 100：将所有生命值不大于其最大生命值 1/3 的敌人的生命值变为 0 | ⬜ |",
     "| 炼狱冰夜 | 3c | 消耗；热气值 100：将所有生命值不大于其最大生命值 1/3 的敌人的生命值变为 0 | ⬜ |\n"
     "| 连续变换 | 0c | 交换你的弃牌堆和抽牌堆（保持各自顺序，不洗牌）。升级：获得保留 | ✅ |"),
]
for a, b in repl:
    if a in text:
        text = text.replace(a, b)
io.open(P, "w", encoding="utf-8", newline="\n").write(text)
print("卡牌清单：已更新")

# ---------- 2) 中英对照 ----------
P2 = r"C:\dev\JinMod\docs\卡牌中英对照.md"
t2 = io.open(P2, encoding="utf-8").read()
rows = [
    ("雪华尘", "Snowflake Dust", "SNOWFLAKE_DUST", "snowflake_dust"),
    ("月下冰楼", "Moonlit Ice Palace", "MOONLIT_ICE_PALACE", "moonlit_ice_palace"),
    ("冰翼月鸣", "Ice Wing Moon Cry", "ICE_WING_MOON_CRY", "ice_wing_moon_cry"),
    ("快速取消", "Quick Cancel", "QUICK_CANCEL", "quick_cancel"),
    ("连续变换", "Continuity Change", "CONTINUITY_CHANGE", "continuity_change"),
]
anchor = "| 雾枪 | Mist Spear | `JINMOD-MIST_SPEAR` | `mist_spear.png` | ✅ 卡池中 |"
add = ""
for cn, en, cid, fn in rows:
    if cid not in t2:
        add += f"\n| {cn} | {en} | `JINMOD-{cid}` | `{fn}.png` | ✅ 卡池中 |"
if add and anchor in t2:
    t2 = t2.replace(anchor, anchor + add)
    io.open(P2, "w", encoding="utf-8", newline="\n").write(t2)
    print("卡牌中英对照：已加入 5 行")

# ---------- 3) 测试指令 ----------
P3 = r"C:\dev\JinMod\docs\测试指令.md"
t3 = io.open(P3, encoding="utf-8").read()
SECTION = """
---

## 新增 5 张牌（测试指令）

```
card JINMOD-SNOWFLAKE_DUST          雪华尘（X 费）
card JINMOD-MOONLIT_ICE_PALACE      月下冰楼
card JINMOD-ICE_WING_MOON_CRY       冰翼月鸣
card JINMOD-QUICK_CANCEL            快速取消
card JINMOD-CONTINUITY_CHANGE       连续变换
```

### 雪华尘
- 有 X 点能量时打出 → 打 3X 次
- 先给敌人 `power JINMOD-FREEZE_POWER 1 1` → 每段伤害 +2

### 月下冰楼
```
card JINMOD-OVERLOAD_BLADE      （先进入超载）
card JINMOD-MOONLIT_ICE_PALACE  （再打月下冰楼）
```
- 不在超载时打出 → 无效果，但仍被消耗
- 打完后超载应立刻结束（力量和回合数一起消失）

### 冰翼月鸣
```
power JINMOD-CHILL_POWER 3 1    （先给目标累计 3 层冰寒）
card JINMOD-ICE_WING_MOON_CRY
```
- 应该是 1 + 3 = 4 段伤害
- 没热气时打出 → 无效果

### 快速取消
```
power JINMOD-CHILL_POWER 4 1    （把冰寒堆到冻结，阈值会变 3）
card JINMOD-QUICK_CANCEL        （重置后阈值回到 2）
```

### 连续变换
- 打出后抽牌堆和弃牌堆互换
- 顺序保持原样（不洗牌）
"""
if "新增 5 张牌（测试指令）" not in t3:
    io.open(P3, "w", encoding="utf-8", newline="\n").write(t3.rstrip() + "\n" + SECTION)
    print("测试指令：已追加")
