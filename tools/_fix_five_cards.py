import io, json

# 1) using
p = r"C:\dev\JinMod\JinModCode\Cards\MoonlitIcePalace.cs"
src = io.open(p, encoding="utf-8").read()
if "using MegaCrit.Sts2.Core.Commands.Builders;" not in src:
    src = src.replace("using MegaCrit.Sts2.Core.Commands;",
                      "using MegaCrit.Sts2.Core.Commands;\nusing MegaCrit.Sts2.Core.Commands.Builders;")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("MoonlitIcePalace: 已补 using")

# 2) 隐藏能力的本地化（照 CHILL_STAGE_POWER 的写法）
for lang, vals in (("zhs", ("冰寒累计", "该敌人本场战斗累计被施加的冰寒层数。", "{Amount}层")),
                   ("eng", ("Chill Applied (Total)", "Total Chill applied to this enemy this combat.", "{Amount}"))):
    q = rf"C:\dev\JinMod\JinMod\localization\{lang}\powers.json"
    obj = json.loads(io.open(q, encoding="utf-8").read())
    obj["JINMOD-CHILL_APPLIED_TOTAL_POWER.title"] = vals[0]
    obj["JINMOD-CHILL_APPLIED_TOTAL_POWER.description"] = vals[1]
    obj["JINMOD-CHILL_APPLIED_TOTAL_POWER.smartDescription"] = vals[2]
    io.open(q, "w", encoding="utf-8", newline="").write(json.dumps(obj, ensure_ascii=False, indent=2) + "\n")
    print(f"{lang}: 已加入隐藏能力文本")