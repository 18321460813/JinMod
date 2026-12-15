using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using JinMod.JinModCode.Powers;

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
    /// 演出用：找出「第一个有攻击意图、且没有被冻结」的敌人来播出手动画。
    ///
    /// 为什么要排除冻结：被冻结的敌人这一回合根本不会出手，而且它的立绘被
    /// FreezeTintDriver 定格住了 —— 动画切过去也会被立刻按回冻结姿势，
    /// 看起来就像「全场没有怪出手」。全都被冻住时返回 null（不播动画）。
    ///
    /// 注意：只用于**动画**。当身判定仍然用 <see cref="FindAttackingEnemy"/>，
    /// 因为冻结的敌人身上依然挂着攻击意图。
    /// </summary>
    public static Creature? FindAttackingEnemyForAnimation(ICombatState? combatState)
    {
        if (combatState == null) return null;

        foreach (var enemy in combatState.Enemies)
        {
            if (enemy.IsDead) continue;
            if (enemy.GetPowerAmount<FreezePower>() > 0) continue;   // 冻结的不出手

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
    /// 找出所有「下一个回合意图包含攻击」的敌人（从左到右）。
    /// 帝皇蟹这种多单位 Boss 会同时有两个（钳子 + 火箭），需要单独判断。
    /// </summary>
    public static List<Creature> FindAttackingEnemies(ICombatState? combatState)
    {
        var result = new List<Creature>();
        if (combatState == null) return result;

        foreach (var enemy in combatState.Enemies)
        {
            if (enemy.IsDead) continue;

            var intents = enemy.Monster?.NextMove?.Intents;
            if (intents == null) continue;

            foreach (var intent in intents)
            {
                if (intent.IntentType != IntentType.Attack) continue;
                result.Add(enemy);
                break;
            }
        }

        return result;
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
