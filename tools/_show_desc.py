import json, io
p = r"C:\dev\JinMod\JinMod\localization\zhs\cards.json"
d = json.loads(io.open(p, encoding="utf-8").read())
ids = ["VOID_SNOWSTORM","ICE_FANG_BLADE","MIST_SPEAR","OVERLOAD_BLADE","SUPER_OVERLOAD_BLADE",
       "SNOWFLAKE_DUST","MOONLIT_ICE_PALACE","ICE_WING_MOON_CRY","QUICK_CANCEL","CONTINUITY_CHANGE"]
for i in ids:
    print(f"--- {i} ---")
    print("  标题:", d.get(f"JINMOD-{i}.title"))
    print("  描述:", d.get(f"JINMOD-{i}.description"))