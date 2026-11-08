import io, json
p = r"C:\dev\JinMod\JinMod\images\charui\anim\anims.json"
d = json.loads(io.open(p, encoding="utf-8").read())
print("=== anims.json 里的动作 ===")
for k, v in d.items():
    if isinstance(v, dict):
        frames = v.get("Frames") or v.get("frames") or v.get("FrameCount")
        fps = v.get("Fps") or v.get("fps")
        print(f"  {k:26} 帧数={frames} fps={fps}")
    else:
        print(f"  {k} = {v}")