#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""给提到「超载」「冰寒」的卡牌/能力自动补上 ExtraHoverTips。"""
import os
import re

ROOT = r"C:\dev\JinMod\JinModCode"

# 文件 -> 需要的提示（overload / chill）
TARGETS = {
    # 超载
    r"Cards\OverloadBlade.cs": ["overload"],
    r"Cards\VoidSnowstorm.cs": ["overload"],
    # 冰寒
    r"Cards\ZeroBlade.cs": ["chill"],
    r"Cards\MistSpear.cs": ["chill"],
    r"Cards\Frostbreak.cs": ["chill"],
    r"Cards\NormalThrow.cs": ["chill"],
    r"Cards\CrystalStrike.cs": ["chill"],
    r"Cards\ShatterIce.cs": ["chill"],
    # 两者都有
    r"Cards\Slash.cs": ["overload", "chill"],
    r"Cards\FrostwingBlade.cs": ["overload", "chill"],
    r"Cards\IceFangBlade.cs": ["overload", "chill"],
    # 能力牌
    r"Powers\IceSealPower.cs": ["chill"],
    r"Powers\BitterColdPower.cs": ["chill"],
}

TIP_CALL = {
    "overload": "OverloadMechanics.CreateTip()",
    "chill": "ChillMechanics.CreateTip()",
}


def ensure_using(text: str, ns: str) -> str:
    line = f"using {ns};"
    if line in text:
        return text
    # 插到最后一个 using 之后
    matches = list(re.finditer(r"^using [^\n]+;\n", text, re.MULTILINE))
    if not matches:
        return line + "\n" + text
    last = matches[-1]
    return text[: last.end()] + line + "\n" + text[last.end():]


def main() -> int:
    for rel, tips in TARGETS.items():
        path = os.path.join(ROOT, rel)
        if not os.path.exists(path):
            print(f"跳过（不存在）: {rel}")
            continue
        text = open(path, encoding="utf-8").read()

        if "ExtraHoverTips" in text:
            print(f"跳过（已有）: {rel}")
            continue

        calls = ", ".join(TIP_CALL[t] for t in tips)
        prop = f"\n    protected override IEnumerable<IHoverTip> ExtraHoverTips => [{calls}];\n"

        # 在构造函数结束的 "    }\n" 后插入
        m = re.search(r"(public \w+\(\)[^\n]*\n\s*\{\s*\}\n)", text)
        if not m:
            print(f"跳过（找不到构造函数）: {rel}")
            continue
        text = text[: m.end()] + prop + text[m.end():]

        text = ensure_using(text, "MegaCrit.Sts2.Core.HoverTips")
        text = ensure_using(text, "JinMod.JinModCode.Mechanics")

        open(path, "w", encoding="utf-8", newline="").write(text)
        print(f"✓ {rel}  <- {', '.join(tips)}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
