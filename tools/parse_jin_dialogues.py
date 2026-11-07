#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""解析用户写的 9 个 docx 对话，输出结构化 JSON 供后续生成。"""
import glob
import json
import os
import re

SRC = r"C:\Users\冯四友\Desktop\琴恩对话"
OUT = r"C:\dev\JinMod\tools\jin_dialogues.json"

# 文件名 → 存在 ID
FILE_TO_ID = {
    "达弗": "DARV",
    "涅奥": "NEOW",
    "诺奴佩普": "NONUPEIPE",
    "欧洛巴斯": "OROBAS",
    "佩尔": "PAEL",
    "坦克斯": "TANX",
    "特兹卡塔拉": "TEZCATARA",
    "瓦库": "VAKKU",        # 修正：游戏里是 VAKUU
    "建筑师": "THE_ARCHITECT",
}
FILE_TO_ID["瓦库"] = "VAKUU"

CN_NAME = {
    "达弗": "达弗", "涅奥": "涅奥", "诺奴佩普": "诺奴佩普", "欧洛巴斯": "欧洛巴斯",
    "佩尔": "佩尔", "坦克斯": "坦克斯", "特兹卡塔拉": "特兹卡塔拉",
    "瓦库": "瓦库", "建筑师": "建筑师",
}
JIN = "琴恩"

GROUP_RE = re.compile(r"^第(.+?)组$")
LINE_RE = re.compile(r"^([^：:]+)[：:](.*)$")


def parse(path):
    from docx import Document
    doc = Document(path)
    groups = []
    name = None
    for para in doc.paragraphs:
        t = para.text.strip()
        if not t:
            continue
        m = GROUP_RE.match(t)
        if m:
            groups.append({"lines": []})
            name = name  # 保持
            continue
        if not groups:
            continue
        m = LINE_RE.match(t)
        if m:
            speaker_raw, text = m.group(1).strip(), m.group(2).strip()
            # 处理 （攻击）/（死亡） 之类的括注
            flags = re.findall(r"[（(]([^）)]+)[）)]", speaker_raw)
            speaker = re.sub(r"[（(][^）)]*[）)]", "", speaker_raw).strip()
            groups[-1]["lines"].append({
                "speaker": speaker,
                "text": text,
                "flags": flags,
            })
        else:
            # 没有「说话者：」的行，当作旁白（游戏里用 char 行 + 斜体）
            groups[-1]["lines"].append({"speaker": "", "text": t, "flags": []})
    return groups


result = {}
for p in sorted(glob.glob(os.path.join(SRC, "*.docx"))):
    base = os.path.basename(p).replace("对话", "").replace(".docx", "")
    aid = FILE_TO_ID.get(base)
    if not aid:
        print(f"跳过（不认识的名字）: {base}")
        continue
    groups = parse(p)
    result[aid] = {"cn": CN_NAME.get(base, base), "groups": groups}
    total = sum(len(g["lines"]) for g in groups)
    print(f"{base:8} → {aid:14} {len(groups)} 组，{total} 行")

with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
    json.dump(result, fh, ensure_ascii=False, indent=2)
print(f"\n已写出 {OUT}")
