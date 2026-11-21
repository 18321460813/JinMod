using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 月下冰楼的结算驱动（隐藏）。
///
/// 卡牌在 OnPlay 里只负责「登记 + 打伤害」，真正数段数、给冰寒推迟到
/// `AfterCardPlayedLate` —— 那时拔刀格挡（`AfterCardPlayed`）补的伤害也已经结算完了。
/// </summary>
public class MoonlitSettlePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!MoonlitSettlement.TryTake(cardPlay, out MoonlitSettlement.Pending pending)) return;

        int unblockedHits = MoonlitSettlement.CountUnblockedHits(pending);

        if (unblockedHits > 0 && pending.Target != null && !pending.Target.IsDead)
        {
            Flash();

            // 逐次给予：一次 1 层，重复 N 次
            //（一次性给 N 层会在达到阈值时转化并把多余层数清空，结果不对）
            for (int i = 0; i < unblockedHits; i++)
            {
                await ChillMechanics.GainChill(choiceContext, pending.Target, 1, Owner, pending.Card);
            }
        }

        if (!MoonlitSettlement.Any)
        {
            await PowerCmd.Remove(this);
        }
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        MoonlitSettlement.Clear();
        return Task.CompletedTask;
    }
}
