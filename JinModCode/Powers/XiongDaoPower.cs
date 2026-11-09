using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models.Cards;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 兄岛。在你的每回合开始时，获得 N 点能量，并将一张「粘液」添加到你的手牌中。
/// （N = 层数，打出多张会叠加）
/// </summary>
public class XiongDaoPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;
        if (Owner.Player == null) return;

        Flash();

        // 获得能量
        await PlayerCmd.GainEnergy(Amount, Owner.Player);

        // 加一张粘液到手牌
        var slimed = combatState.CreateCard<Slimed>(Owner.Player);
        await CardPileCmd.AddGeneratedCardToCombat(slimed, PileType.Hand, Owner.Player);
    }
}
