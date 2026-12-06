using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 须佐形态。
///
/// 效果：
///   · 你的回合开始时，将 1 张「须佐单元」加入手牌
///   · 你的回合结束时，若本回合没有敌人死亡，失去 1 点生命
///
/// 「本回合有没有敌人死亡」的记法参考原版愚者的「炫技」(ShowOffPower)：
/// 自己维护一个「本回合」标记，回合开始清、回合结束结算。
/// </summary>
public class SusanooFormPower : JinModPower
{
    /// <summary>本回合是否有敌人死亡（回合开始清零）。</summary>
    private bool _enemyDiedThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    // 状态栏悬浮时也把「须佐单元」弹出来
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<Cards.SusanooUnit>()];

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;

        _enemyDiedThisTurn = false;

        if (Owner.Player is not { } player) return;

        // 回合开始：给一张须佐单元
        await JinCards.AddToHand<Cards.SusanooUnit>(new ThrowingPlayerChoiceContext(), player);
    }

    public override Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature target,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (target.Side != Owner.Side)
        {
            _enemyDiedThisTurn = true;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;

        if (!_enemyDiedThisTurn)
        {
            // 「失去生命」= 不可格挡、不吃力量/易伤；和原版「放血」同一套写法
            await CreatureCmd.Damage(
                choiceContext,
                Owner,
                1m,
                ValueProp.Unblockable | ValueProp.Unpowered,
                null,
                null,
                null);
        }

        _enemyDiedThisTurn = false;
    }
}
