import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinStanceDescriptionPatch.cs"
src = io.open(p, encoding="utf-8").read()
if "using System.Collections.Generic;" not in src:
    src = src.replace("using System;\n", "using System;\nusing System.Collections.Generic;\n")
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("已补 using System.Collections.Generic")
else:
    print("已有 using")