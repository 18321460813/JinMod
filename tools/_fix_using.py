import io
p = r"C:\dev\JinMod\JinModCode\Patches\ArchaicToothPatch.cs"
src = io.open(p, encoding="utf-8").read()
if "using MegaCrit.Sts2.Core.Commands;" not in src:
    src = src.replace("using MegaCrit.Sts2.Core.Entities.Players;",
                      "using MegaCrit.Sts2.Core.Commands;\nusing MegaCrit.Sts2.Core.Entities.Players;")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("已补 using")