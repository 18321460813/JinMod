import io, json

# 卡面文本：范围改成变量
p = r"C:\dev\JinMod\JinMod\localization\zhs\cards.json"
d = json.loads(io.open(p, encoding="utf-8").read())
d["JINMOD-QUICK_CANCEL.description"] = "热气值50：重置{Scope}冻结所需的冰寒阈值。"
io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")
print("zhs:", d["JINMOD-QUICK_CANCEL.description"])

p = r"C:\dev\JinMod\JinMod\localization\eng\cards.json"
d = json.loads(io.open(p, encoding="utf-8").read())
d["JINMOD-QUICK_CANCEL.description"] = "Heat 50: Reset the Chill threshold required to Freeze {Scope}."
io.open(p, "w", encoding="utf-8", newline="").write(json.dumps(d, ensure_ascii=False, indent=2) + "\n")
print("eng:", d["JINMOD-QUICK_CANCEL.description"])