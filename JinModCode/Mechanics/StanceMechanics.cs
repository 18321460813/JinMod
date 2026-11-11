using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 当身：全局条件，只要「存在任一敌人的意图是攻击」就满足。
/// 带「当身：」描述的牌在这个条件下才会触发额外效果。
/// </summary>
public static class StanceMechanics
{
    public static bool IsActive(ICombatState? combatState)
        => FindAttackingEnemy(combatState) != null;

    /// <summary>
    /// 找出「下一个回合意图是攻击」的第一个敌人（当身就是冲它去的）。
    /// 没有就返回 null。
    /// </summary>
    public static Creature? FindAttackingEnemy(ICombatState? combatState)
    {
        if (combatState == null) return null;

        foreach (var enemy in combatState.Enemies)
        {
            if (enemy.IsDead) continue;

            var intents = enemy.Monster?.NextMove?.Intents;
            if (intents == null) continue;

            foreach (var intent in intents)
            {
                if (intent.IntentType == IntentType.Attack) return enemy;
            }
        }

        return null;
    }

    /// <summary>
    /// 卡牌悬浮时显示的「当身」关键词说明（对应 localization/&lt;lang&gt;/static_hover_tips.json）。
    /// </summary>
    public static IHoverTip CreateTip()
    {
        return new HoverTip(
            new LocString("static_hover_tips", "JINMOD_STANCE.title"),
            new LocString("static_hover_tips", "JINMOD_STANCE.description"));
    }
}
