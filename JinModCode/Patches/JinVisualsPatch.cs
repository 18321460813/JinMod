using Godot;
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

        float targetHeight = 320f;
        Control? bounds = __instance.Bounds;
        if (bounds != null && bounds.Size.Y > 1f) targetHeight = bounds.Size.Y;

        var anim = new JinAnimatedBody
        {
            Name = "JinBody",
            TargetHeight = targetHeight,
            Entity = creature.Entity,
        };
        __instance.AddChild(anim);
        anim.Position = Vector2.Zero;

        MainFile.Logger.Info($"[JinMod] 立绘挂载于视觉节点，目标高 {targetHeight}");
    }
}
