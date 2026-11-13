using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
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
        bool hitEnemy = false;
        foreach (DamageTargetData data in targetData)
        {
            Creature? target = data.target;
            if (target == null || target.IsDead) continue;
            if (target.Monster != null) { hitEnemy = true; break; }
        }
        if (!hitEnemy) return;

        JinAnimatedBody.Active?.PlayAttack();
    }
}
