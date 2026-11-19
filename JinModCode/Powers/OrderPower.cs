using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 秩序的状态（参考原版「迭代」IterationPower 的「每回合第一次」判定）。
///
///   · 每回合玩家第一次获得负面效果时，抽 Amount 张牌
///   · 每回合只触发一次（回合开始重置）
///
/// 「获得负面效果」= 自己身上被施加了 PowerType.Debuff 的能力（易伤、虚弱、脆弱、缓慢…），
/// 用 AfterPowerAmountChanged 监听，和酷寒监听冻结是同一套写法。
/// </summary>
public class OrderPower : JinModPower
{
    private bool _usedThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (_usedThisTurn) return;
        if (amount <= 0) return;
        if (power.Type != PowerType.Debuff) return;
        if (power.Owner != Owner) return;
        if (Owner.Player is not { } player) return;

        _usedThisTurn = true;
        Flash();
        await CardPileCmd.Draw(choiceContext, Amount, player);
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
        {
            _usedThisTurn = false;
        }

        return Task.CompletedTask;
    }
}
