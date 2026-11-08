import io
p = r"C:\dev\JinMod\JinModCode\Cards\VoidSnowstorm.cs"
src = io.open(p, encoding="utf-8").read()
if "using MegaCrit.Sts2.Core.Localization.DynamicVars;" not in src:
    src = src.replace("using MegaCrit.Sts2.Core.Models.Powers;",
                      "using MegaCrit.Sts2.Core.Localization.DynamicVars;\nusing MegaCrit.Sts2.Core.Models.Powers;\nusing MegaCrit.Sts2.Core.ValueProps;")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("已补 using")