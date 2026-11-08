import io, json
p = r"C:\dev\JinMod\JinMod\images\charui\anim\anims.json"
d = json.loads(io.open(p, encoding="utf-8").read())
def walk(o, ind=0):
    if isinstance(o, dict):
        for k, v in o.items():
            if isinstance(v, (dict, list)):
                print("  " * ind + f"{k}:")
                walk(v, ind + 1)
            else:
                print("  " * ind + f"{k}: {v}")
    elif isinstance(o, list):
        print("  " * ind + f"[{len(o)} 项] {o[:4]}...")
walk(d)