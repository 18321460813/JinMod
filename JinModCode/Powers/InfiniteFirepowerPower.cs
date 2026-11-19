using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 无限火力的状态：每当一名敌人被冻结时，获得 Amount 点能量。
///
/// 监听方式和酷寒（BitterColdPower）完全一致：盯住 FreezePower 的层数增加。
/// 没有「每回合一次」的限制 —— 一回合冻住两个敌人就回两次能量。
/// </summary>
public class InfiniteFirepowerPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is not FreezePower) return;
        if (amount <= 0) return;
        if (power.Owner == Owner) return;        // 自己被冻结不算
        if (power.Owner.IsDead) return;          // 已经死了的不算
        if (Owner.Player is not { } player) return;

        Flash();
        await PlayerCmd.GainEnergy(Amount, player);
    }
}
