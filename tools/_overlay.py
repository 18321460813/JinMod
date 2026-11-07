import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
content = '''using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 把战斗中的角色立绘替换成琴恩的动画。
///
/// 立绘挂在战斗场景容器上（而不是角色节点下），位置跟随角色全局坐标，
/// 避免受角色节点自身的裁剪 / 材质影响。
/// </summary>
[HarmonyPatch(typeof(NCreatureVisuals), nameof(NCreatureVisuals._Ready))]
public static class JinVisualsPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreatureVisuals __instance)
    {
        NCreature? creature = null;
        for (Node? n = __instance.GetParent(); n != null; n = n.GetParent())
        {
            if (n is NCreature c) { creature = c; break; }
        }
        if (creature?.Entity?.Player?.Character is not Character.JinMod) return;

        Node2D? body = __instance.Body;
        if (body == null) return;
        body.Visible = false;

        // 找战斗场景容器当父节点（跳过角色节点，避免它的裁剪/材质）
        Node? host = creature.GetParent();
        for (Node? n = creature.GetParent(); n != null; n = n.GetParent())
        {
            if (n is Control ctrl && ctrl.Size.X > 1000f) { host = n; break; }
        }
        if (host == null) host = creature.GetParent();

        float targetHeight = 320f;
        Control? bounds = __instance.Bounds;
        if (bounds != null && bounds.Size.Y > 1f) targetHeight = bounds.Size.Y;

        var anim = new JinAnimatedBody
        {
            Name = "JinBody",
            TargetHeight = targetHeight,
            Entity = creature.Entity,
        };
        host.AddChild(anim);
        anim.GlobalPosition = creature.GlobalPosition;

        MainFile.Logger.Info("[JinMod] 立绘挂载: " + host.GetType().Name + ", 位置 " + anim.GlobalPosition);
    }
}
'''
io.open(p, "w", encoding="utf-8", newline="").write(content)
print("patch rewritten: detached overlay")