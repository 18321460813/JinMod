using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 迷你琴恩（稀有遗物）。每回合你第一次获得负面效果时，获得 1 点力量。
///
/// 「获得负面效果」的判定和卡牌「秩序」完全一致：
/// AfterPowerAmountChanged 里看 owner 身上是否被施加了 PowerType.Debuff 的能力。
/// 每回合只触发一次，回合开始重置。
/// </summary>
public class MiniJin : JinModRelic
{
    private bool _usedThisTurn;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (_usedThisTurn) return;
        if (amount <= 0) return;
        if (Owner?.Creature == null) return;
        if (power.Type != PowerType.Debuff) return;
        if (power.Owner != Owner.Creature) return;

        _usedThisTurn = true;
        Flash();

        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner != null && player == Owner)
        {
            _usedThisTurn = false;
        }

        return Task.CompletedTask;
    }
}
