import io
P = r"C:\dev\JinMod\docs\测试指令.md"
text = io.open(P, encoding="utf-8").read()
SECTION = """
---

## 死亡动作

| 方式 | 说明 |
|---|---|
| `jinanim death` | 直接预览 13 帧死亡动作 |
| `die` | 直接判定失败（会触发死亡动作） |
| `kill all` 后再死 | 同上 |

调参（`visuals.json`）：

```json
"DeathFps": 10,                       // 播放速度
"AnimOffsets": { "death": { "X": 0, "Y": 0 } },   // 整套平移
"FrameOffsets": { "death": [ 13 项 ] }             // 逐帧微调
```

逐帧调的时候，第 i 项对应第 i 帧；单位是画布像素（1 屏幕像素 ≈ 2.2）。
"""
if "## 死亡动作" not in text:
    io.open(P, "w", encoding="utf-8", newline="").write(text.rstrip() + "\n" + SECTION)
    print("测试指令.md：已追加死亡动作说明")
else:
    print("已存在")