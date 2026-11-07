#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""给「超级强的超载绝刀」加中英本地化。"""
import io
import json

ENTRIES = {
    "zhs": {
        "title": "超级强的超载绝刀",
        "description": "进入超载状态，持续{OverloadPower:diff()}回合。抽{Cards:diff()}张牌。",
    },
    "eng": {
        "title": "Super Overload Blade",
        "description": "Enter Overload for {OverloadPower:diff()} turns. Draw {Cards:diff()} cards.",
    },
}

for lang, data in ENTRIES.items():
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\cards.json"
    with io.open(p, encoding="utf-8") as fh:
        obj = json.load(fh)
    obj["JINMOD-SUPER_OVERLOAD_BLADE.title"] = data["title"]
    obj["JINMOD-SUPER_OVERLOAD_BLADE.description"] = data["description"]
    with io.open(p, "w", encoding="utf-8", newline="") as fh:
        fh.write(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")
    print(f"{lang}: 已加入 2 条")

print("\n=== 中文条目 ===")
obj = json.loads(io.open(r"C:\dev\JinMod\JinMod\localization\zhs\cards.json", encoding="utf-8").read())
for k in ("JINMOD-SUPER_OVERLOAD_BLADE.title", "JINMOD-SUPER_OVERLOAD_BLADE.description"):
    print(" ", k, "=", obj[k])
