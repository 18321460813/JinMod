import json
d = json.load(open(r"C:\dev\JinMod\tools\jin_dialogues.json", encoding="utf-8"))
for g in d["THE_ARCHITECT"]["groups"]:
    print("--- 组 ---")
    for ln in g["lines"]:
        print(f"  speaker={ln['speaker']!r:8} flags={ln['flags']}  text={ln['text']!r}")