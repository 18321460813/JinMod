import io, os, shutil

# 1) 移除补丁里挂冻结视觉的分支
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
src = io.open(p, encoding="utf-8").read()

block = """        if (creature?.Entity == null) return;

        // 敌人：挂冻结视觉（自己轮询冻结层数）
        if (creature.Entity.Monster != null)
        {
            var freeze = new JinMod.JinModCode.Visuals.FreezeVfx
            {
                Name = "JinFreezeVfx",
                Host = creature,
            };
            __instance.AddChild(freeze);
            return;
        }

        if (creature.Entity.Player?.Character is not Character.JinMod) return;"""

original = "        if (creature?.Entity?.Player?.Character is not Character.JinMod) return;"

if block in src:
    src = src.replace(block, original)
    io.open(p, "w", encoding="utf-8", newline="").write(src)
    print("补丁：已恢复原样（移除冻结分支）")
else:
    print("补丁：没找到冻结分支，可能已恢复")

# 2) 删除特效代码与资源
for f in (r"C:\dev\JinMod\JinModCode\Visuals\FreezeVfx.cs",
          r"C:\dev\JinMod\tools\make_ice_vfx.py",
          r"C:\dev\JinMod\tools\_attach_freeze.py",
          r"C:\dev\JinMod\tools\_fix_freeze_host.py",
          r"C:\dev\JinMod\tools\_check_vfx_pack.py",
          r"C:\dev\JinMod\tools\_doc_freeze_test.py",
          r"C:\dev\JinMod\tools\_fx_contact.py"):
    if os.path.exists(f):
        os.remove(f)
        print("删除", os.path.basename(f))

d = r"C:\dev\JinMod\JinMod\images\vfx"
if os.path.isdir(d):
    shutil.rmtree(d)
    print("删除目录 images\\vfx")