#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""给「秩序之力」加本地化条目（eng + zhs）。"""
import io
import json

ENTRIES = {
    "eng": {
        "title": "Order Power",
        "description": "Every 2 cards you play, gain 25 Heat.",
        "flavor": "Order does not forgive. It simply endures.",
    },
    "zhs": {
        "title": "秩序之力",
        "description": "你每打出2张牌，获得25点热气值。",
        "flavor": "秩序不宽恕，只是长存。",
    },
}

for lang, data in ENTRIES.items():
    p = rf"C:\dev\JinMod\JinMod\localization\{lang}\relics.json"
    with io.open(p, encoding="utf-8") as fh:
        obj = json.load(fh)
    obj["JINMOD-ORDER_POWER.title"] = data["title"]
    obj["JINMOD-ORDER_POWER.description"] = data["description"]
    obj["JINMOD-ORDER_POWER.flavor"] = data["flavor"]
    with io.open(p, "w", encoding="utf-8", newline="") as fh:
        fh.write(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")
    print(f"{lang}: 已加入 3 条")
