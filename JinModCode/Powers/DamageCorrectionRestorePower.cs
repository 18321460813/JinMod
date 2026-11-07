using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 伤害修正的正面效果：层数 = 本回合因伤害修正失去的力量。
/// 回合结束时获得等量力量，随后自身被移除（下回合出牌时会重新叠）。
/// </summary>
public class DamageCorrectionRestorePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        if (Amount <= 0)
        {
            await PowerCmd.Remove(this);
            return;
        }

        // 归还本回合失去的力量
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, Amount, Applier, null, silent: true);

        await PowerCmd.Remove(this);
    }
}
