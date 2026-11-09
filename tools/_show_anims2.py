import io, json
d = json.loads(io.open(r"C:\dev\JinMod\JinMod\images\charui\anim\anims.json", encoding="utf-8").read())
for k in ("ice_fang_blade", "ice_fang_blade_od"):
    v = d["anims"].get(k, {})
    print(f"  {k}: canvas={v.get('canvas')} y_offset={v.get('y_offset')} fps={v.get('fps')}")