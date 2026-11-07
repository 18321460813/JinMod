import io, os
p = r"C:\dev\JinMod\JinModCode\Patches\JinVisualsPatch.cs"
content = '''using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 把战斗中的角色立绘替换成琴恩的动画。
/// 做法：等原版视觉节点就绪后隐藏占位身体，挂上自己的 AnimatedSprite2D。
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

        // 诊断：打印视觉节点祖先链，找出裁剪来源
        var chain = new System.Text.StringBuilder();
        for (Node? n = __instance; n != null; n = n.GetParent())
        {
            chain.Append(n.GetType().Name).Append(':').Append(n.Name);
            if (n is Control ctrl) chain.Append("[clip=").Append(ctrl.ClipContents).Append(",size=").Append(ctrl.Size).Append(']');
            chain.Append(" <- ");
        }
        MainFile.Logger.Info("[JinMod] 视觉链: " + chain);

        MainFile.Logger.Info("[JinMod] 已替换战斗立绘（目标高 " + targetHeight + "）");
    }
}
'''
io.open(p, "w", encoding="utf-8", newline="").write(content)
print("patch rewritten")