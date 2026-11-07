import io
p = r"C:\dev\JinMod\tools\generate_jin_dialogues.py"
src = io.open(p, encoding="utf-8").read()

old = """            for li, ln in enumerate(g["lines"]):
                kind = "char" if ln["speaker"] == "琴恩" else "ancient"
                loc[f"{aid}.talk.{CHAR_KEY}.{gi}-{li}.{kind}"] = ln["text"]"""

new = """            for li, ln in enumerate(g["lines"]):
                kind = "char" if ln["speaker"] == "琴恩" else "ancient"
                key = f"{aid}.talk.{CHAR_KEY}.{gi}-{li}"
                loc[f"{key}.{kind}"] = ln["text"]

                # 非末行要提供按钮文本：下一句是古者说 → 「回答」，是琴恩说 → 「继续」
                if li < n - 1:
                    nxt = g["lines"][li + 1]["speaker"]
                    loc[f"{key}.next"] = "回答" if nxt != "琴恩" else "继续\"""" 

assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("生成器已加入 .next 键")