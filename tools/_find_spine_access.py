import re
paths = {
    "sts2": r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll",
    "BaseLib": r"D:\Steam\steamapps\common\Slay the Spire 2\mods\BaseLib\BaseLib.dll",
}
for k, p in paths.items():
    d = open(p, "rb").read()
    print(k, "SpineAnimationAccess:", d.count(b"SpineAnimationAccess"),
          " SetTimeScale:", d.count(b"SetTimeScale"))