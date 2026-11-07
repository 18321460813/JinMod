#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""修正两处卡名：虚空阵雪风 → 虚空刃雪风，冰牙冰刃 → 冻牙冰刃。"""
import io
import os

ROOT = r"C:\dev\JinMod"
REPL = {
    "虚空阵雪风": "虚空刃雪风",
    "冰牙冰刃": "冻牙冰刃",
}

SKIP_DIRS = {"art_src", "dist", ".godot", "backup"}
EXTS = {".cs", ".json", ".md", ".mm", ".txt", ".ps1", ".cmd"}

changed = []
for base, dirs, files in os.walk(ROOT):
    dirs[:] = [d for d in dirs if d not in SKIP_DIRS]
    for f in files:
        if os.path.splitext(f)[1].lower() not in EXTS:
            continue
        p = os.path.join(base, f)
        try:
            with io.open(p, encoding="utf-8") as fh:
                text = fh.read()
        except (UnicodeDecodeError, PermissionError):
            continue
        new = text
        for a, b in REPL.items():
            new = new.replace(a, b)
        if new != text:
            with io.open(p, "w", encoding="utf-8", newline="") as fh:
                fh.write(new)
            n = sum(text.count(a) for a in REPL)
            changed.append((os.path.relpath(p, ROOT), n))

print(f"修改 {len(changed)} 个文件：")
for rel, n in changed:
    print(f"  {rel}  ({n} 处)")

# 校验
left = []
for base, dirs, files in os.walk(ROOT):
    dirs[:] = [d for d in dirs if d not in SKIP_DIRS]
    for f in files:
        if os.path.splitext(f)[1].lower() not in EXTS:
            continue
        p = os.path.join(base, f)
        try:
            text = io.open(p, encoding="utf-8").read()
        except (UnicodeDecodeError, PermissionError):
            continue
        for a in REPL:
            if a in text:
                left.append((os.path.relpath(p, ROOT), a))

print("\n=== 残留检查 ===")
print("  ✅ 已全部替换" if not left else f"  仍有 {len(left)} 处：{left}")
