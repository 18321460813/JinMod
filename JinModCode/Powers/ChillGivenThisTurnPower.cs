using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 隐藏标记：本回合是否给予过冰寒。
/// 突晶击这类「若本回合使角色获得过冰寒」的牌用它判断。
/// 该方回合结束时自动移除，所以天然是「本回合」语义。
/// </summary>
public class ChillGivenThisTurnPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;

        await PowerCmd.Remove(this);
    }
}
