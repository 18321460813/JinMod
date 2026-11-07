p = r"D:\Steam\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64\sts2.dll"
d = open(p, "rb").read()
i = d.find(b"SpineAnimationAccess")
print("位置:", hex(i) if i >= 0 else "无")
print("前 120 字节:", d[max(0,i-120):i].decode("utf-8", "ignore"))
print("后 120 字节:", d[i:i+120].decode("utf-8", "ignore"))