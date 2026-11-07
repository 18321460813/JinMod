#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""给 visuals.json 补上 death 的调参条目（保持紧凑排版）。"""
import io
import json

P = r"D:\Steam\steamapps\common\Slay the Spire 2\mods\JinMod\visuals.json"
text = io.open(P, encoding="utf-8").read()

if '"death"' not in text:
    text = text.replace('  "AttackFps": 16,', '  "AttackFps": 16,\n  "DeathFps": 10,')
    text = text.replace('    "attack": 1\n', '    "attack": 1,\n    "death": 1\n')
    text = text.replace('    "attack": { "X": 0, "Y": 0 }\n',
                        '    "attack": { "X": 0, "Y": 0 },\n    "death": { "X": 0, "Y": 0 }\n')
    zeros = ", ".join(['{ "X": 0, "Y": 0 }'] * 13)
    text = text.replace('    "attack": [ { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 } ]\n',
                        '    "attack": [ { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 }, { "X": 0, "Y": 0 } ],\n    "death": [ ' + zeros + ' ]\n')
    io.open(P, "w", encoding="utf-8", newline="").write(text)
    print("visuals.json: 已加入 death 条目")

d = json.loads(io.open(P, encoding="utf-8").read())
print("DeathFps =", d.get("DeathFps"))
print("FrameOffsets.death 帧数 =", len(d["FrameOffsets"].get("death", [])))
print("AnimOffsets.death =", d["AnimOffsets"].get("death"))
print("AnimScales.death =", d["AnimScales"].get("death"))
