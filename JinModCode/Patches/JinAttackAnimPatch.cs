using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 轻攻击动作：当「我们的牌」造成伤害时播放。
///
/// 0.113.0 起伤害结算收敛到唯一的核心重载：
///   Damage(ctx, IEnumerable&lt;DamageTargetData&gt; targetData, decimal amount, ValueProp props,
///          Creature? dealer, CardModel? cardSource, CardPlay? cardPlay, ModifyDamageHookType = All)
/// 其它所有重载（含旧的 IEnumerable&lt;Creature&gt; + decimal + cardSource 那个）都已删掉或改成转发到这里。
/// 所以这里只挂核心重载一次，单体和群伤都能覆盖。
///
/// 另外负责「打谁就朝谁」：只打一个敌人时把立绘转向它（帝皇蟹那种两个单位的 Boss 也一样），
/// 群伤 / 演出进行中则不动朝向，免得把当身、五闪的朝向打乱。
/// </summary>
[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Damage),
    new[]
    {
        typeof(PlayerChoiceContext),
        typeof(IEnumerable<DamageTargetData>),
        typeof(decimal),
        typeof(ValueProp),
        typeof(Creature),
        typeof(CardModel),
        typeof(CardPlay),
        typeof(ModifyDamageHookType),
    })]
public static class JinAttackAnimPatch
{
    [HarmonyPostfix]
    public static void Postfix(IEnumerable<DamageTargetData>? targetData, CardModel? cardSource)
    {
        if (cardSource == null) return;
        if (cardSource.Owner?.Character is not Character.JinMod) return;

        // 只有「打向敌人」的伤害才算攻击动作。
        // 敌人攻击我们时，某些路径也会带上玩家的牌作为来源，所以必须校验目标。
        if (targetData == null) return;

        Creature? single = null;
        int enemies = 0;
        foreach (DamageTargetData data in targetData)
        {
            Creature? target = data.target;
            if (target == null || target.IsDead) continue;
            if (target.Monster == null) continue;

            enemies++;
            single = target;
        }

        if (enemies == 0) return;

        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body != null && GodotObject.IsInstanceValid(body))
        {
            // 只打一个单位 → 转向它；多目标（群伤）或正在演当身/五闪时不打断现有朝向
            if (enemies == 1 && !body.IsPerformingMove)
            {
                NCreature? node = single!.GetCreatureNode();
                if (node != null) body.SetFacingTowards(node.GlobalPosition.X);
            }

            body.PlayAttack();
        }
    }
}
