using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 确反的蓄力：在你的下个回合开始时，换成 Amount 层「伤害翻倍」，然后自己消失。
///
/// 完全照原版静默猎手「暗影步」的 ShadowStepPower 写的：
/// 结算时机放在 AfterSideTurnStart，所以是「下一个回合」而不是当前回合。
/// </summary>
public class CounterReadyPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;

        await PowerCmd.Apply<DoubleDamagePower>(
            new ThrowingPlayerChoiceContext(),
            Owner,
            Amount,
            Owner,
            null);

        await PowerCmd.Remove(this);
    }
}
