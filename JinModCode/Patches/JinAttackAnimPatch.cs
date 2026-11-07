using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 轻攻击动作：当「我们的牌」造成伤害时播放。
/// 挂在 CreatureCmd.Damage 的实现重载上（其余重载都转发到它）。
/// </summary>
[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Damage),
    new[] { typeof(PlayerChoiceContext), typeof(IEnumerable<Creature>), typeof(decimal),
            typeof(ValueProp), typeof(Creature), typeof(CardModel), typeof(CardPlay) })]
public static class JinAttackAnimPatch
{
    [HarmonyPostfix]
    public static void Postfix(IEnumerable<Creature>? targets, CardModel? cardSource)
    {
        if (cardSource == null) return;
        if (cardSource.Owner?.Character is not Character.JinMod) return;

        // 只有「打向敌人」的伤害才算攻击动作。
        // 敌人攻击我们时，某些路径也会带上玩家的牌作为来源，所以必须校验目标。
        if (targets == null) return;
        bool hitEnemy = false;
        foreach (Creature t in targets)
        {
            if (t == null || t.IsDead) continue;
            if (t.Monster != null) { hitEnemy = true; break; }
        }
        if (!hitEnemy) return;

        JinAnimatedBody.Active?.PlayAttack();
    }
}
