using System;
using System.Linq;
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
///
/// 还要额外处理**游戏结束画面的死亡立绘**：那个界面不沿用战斗里的 NCreature，
/// 而是用 `player.Creature.CreateVisuals()` 现造一个、直接挂到它自己的容器下，
/// 并且只驱动 Spine 的 "die" 动画。琴恩没有 Spine，于是会露出默认（铁甲战士）的死亡动作。
/// 这里用「父节点链里找不到 NCreature」识别这种孤儿立绘，改用 run 的角色判断，
/// 换成我们的立绘并直接播死亡。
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
            if (n is NCreature c)
            {
                creature = c;
                break;
            }
        }

        bool orphan = creature == null;      // 没有 NCreature 父节点 = 游戏结束画面的死亡立绘
        bool isJin = creature?.Entity?.Player?.Character is Character.JinMod;

        if (orphan)
        {
            isJin = IsJinRun();
            if (!isJin) return;

            MainFile.Logger.Info("[JinMod] 立绘挂载：游戏结束画面的死亡立绘（无 NCreature 父节点）");
        }
        else if (!isJin)
        {
            return;
        }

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
            Entity = creature?.Entity,
        };
        __instance.AddChild(anim);
        anim.Position = Vector2.Zero;

        if (orphan)
        {
            // 这个立绘本来就是要「躺下」的，直接进死亡状态（内含死亡语音）
            anim.PlayDeath();
        }

        MainFile.Logger.Info($"[JinMod] 立绘挂载于视觉节点，目标高 {targetHeight}");
    }

    /// <summary>当前 run 的角色是不是琴恩（非战斗场景没有 NCreature 可查，只能读 run 状态）。</summary>
    private static bool IsJinRun() => JinRunInfo.IsJinRun();
}
