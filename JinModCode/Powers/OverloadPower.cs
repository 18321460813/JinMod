using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 超载。层数 = 剩余回合数，每回合结束时减少 1 层（和易伤/虚弱一样）。
/// 进入时获得 2 点力量，结束时失去这 2 点力量。
/// 期间打出的部分牌会额外触发其「超载：」描述。
/// </summary>
public class OverloadPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;

        // 最后一层：先把这 2 点力量还回去，再减层（减到 0 时能力会被移除）
        if (Amount <= 1)
        {
            await RemoveOverloadStrength(choiceContext);
        }

        await PowerCmd.Decrement(this);
    }

    private async Task RemoveOverloadStrength(PlayerChoiceContext choiceContext)
    {
        var strength = Owner.GetPower<StrengthPower>();
        if (strength == null) return;

        await PowerCmd.ModifyAmount(choiceContext, strength, -2m, Owner, null, silent: true);
    }
}
