#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把用户写的琴恩对话生成：本地化条目 + C# 数据表。"""
import io
import json
import re

DATA = r"C:\dev\JinMod\tools\jin_dialogues.json"
LOC_DIR = r"C:\dev\JinMod\JinMod\localization"
CS_OUT = r"C:\dev\JinMod\JinModCode\Patches\JinAncientDialogueData.cs"

# 角色的模型 ID entry（BaseLib 会给自定义角色加前缀）
CHAR_KEY = "JINMOD-JIN_MOD"

MARKER_RE = re.compile(r"^(琴恩|建筑师)[（(](攻击|死亡)[）)]$")


def normalize(text: str) -> str:
    """把伪代码里的换行符写法统一成真正的换行。"""
    text = text.replace("\\n", "\n").replace("/n", "\n")
    return text


def load():
    with io.open(DATA, encoding="utf-8") as fh:
        return json.load(fh)


def process(raw):
    """把解析结果整理为：每组 = 台词列表（含说话者）+ 标记。"""
    out = {}
    for aid, info in raw.items():
        groups = []
        for g in info["groups"]:
            lines = []
            marks = set()
            for ln in g["lines"]:
                txt = ln["text"].strip()
                m = MARKER_RE.match(txt)
                if m:
                    marks.add(f"{m.group(1)}:{m.group(2)}")
                    continue
                # 兼容「说话者（攻击）：台词」已被 parser 拆开的情况
                if not txt:
                    continue
                lines.append({
                    "speaker": ln["speaker"],
                    "text": normalize(txt),
                    "flags": ln["flags"],
                })
            groups.append({"lines": lines, "marks": sorted(marks)})
        out[aid] = {"cn": info["cn"], "groups": groups}
    return out


def attackers(group):
    """琴恩/建筑师的攻击标记 → ArchitectAttackers 枚举名。"""
    marks = set(group["marks"])
    for ln in group["lines"]:
        for f in ln["flags"]:
            if f == "攻击":
                marks.add("琴恩:攻击" if ln["speaker"] == "琴恩" else "建筑师:攻击")

    jin_dies = any(m == "琴恩:死亡" for m in marks)
    jin_attacks = any(m == "琴恩:攻击" for m in marks)
    arch_attacks = any(m == "建筑师:攻击" for m in marks) or jin_dies

    if jin_attacks and arch_attacks:
        return "Both"
    if arch_attacks:
        return "Architect"
    if jin_attacks:
        return "Player"
    return "Both"


def main():
    data = process(load())

    loc = {}
    cs_rows = []

    for aid in sorted(data):
        info = data[aid]
        cn = info["cn"]
        args = []
        for gi, g in enumerate(info["groups"]):
            n = len(g["lines"])
            for li, ln in enumerate(g["lines"]):
                kind = "char" if ln["speaker"] == "琴恩" else "ancient"
                key = f"{aid}.talk.{CHAR_KEY}.{gi}-{li}"
                loc[f"{key}.{kind}"] = ln["text"]

                # 非末行要提供按钮文本：下一句是古者说 → 「回答」，是琴恩说 → 「继续」
                if li < n - 1:
                    nxt = g["lines"][li + 1]["speaker"]
                    loc[f"{key}.next"] = "回答" if nxt != "琴恩" else "继续"
            end = attackers(g)
            args.append(f'                new AncientDialogue({", ".join([chr(34) + chr(34)] * n) or chr(34) + chr(34)}) '
                        f'{{ VisitIndex = {gi}, EndAttackers = ArchitectAttackers.{end} }},')
        cs_rows.append((aid, cn, args))

    # 写本地化（中英都写中文文本，英文位以后可替换）
    for lang in ("zhs", "eng"):
        p = f"{LOC_DIR}\\{lang}\\ancients.json"
        with io.open(p, encoding="utf-8") as fh:
            old = json.load(fh)
        merged = dict(old)
        # 删掉旧模板里带 -attack / 旧 demo 的键
        for k in list(merged):
            if k.startswith(tuple(f"{a}.talk.{CHAR_KEY}" for a in data)):
                del merged[k]
        merged.update(loc)
        with io.open(p, "w", encoding="utf-8", newline="") as fh:
            fh.write(json.dumps(merged, ensure_ascii=False, indent=2) + "\n")
        print(f"{lang}: {len(merged)} 条")

    # 生成 C# 数据表
    lines = [
        "// 由 tools/generate_jin_dialogues.py 自动生成，请勿手改",
        "using System.Collections.Generic;",
        "using MegaCrit.Sts2.Core.Entities.Ancients;",
        "",
        "namespace JinMod.JinModCode.Patches;",
        "",
        "internal static class JinAncientDialogueData",
        "{",
        f'    public const string CharKey = "{CHAR_KEY}";',
        "",
        "    /// <summary>存在 ID → 三组对话（按 VisitIndex 0/1/2）。</summary>",
        "    internal static readonly Dictionary<string, List<AncientDialogue>> Dialogues = new()",
        "    {",
    ]
    for aid, cn, args in cs_rows:
        lines.append(f'        ["{aid}"] = new List<AncientDialogue>   // {cn}')
        lines.append("        {")
        lines.extend(args)
        lines.append("        },")
    lines += ["    };", "}", ""]

    with io.open(CS_OUT, "w", encoding="utf-8", newline="") as fh:
        fh.write("\n".join(lines))
    print(f"\n已生成 {CS_OUT}")
    print(f"对话存在数 {len(data)}，本地化条目 {len(loc)} 条")


if __name__ == "__main__":
    main()
