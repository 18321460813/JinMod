using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 雪女（罕见遗物）。当一名敌人被冻结时，抽 1 张牌。
///
/// 监听方式和「酷寒 / 无限火力」一致：盯住 FreezePower 的层数增加。
/// 没有每回合一次的限制。
/// </summary>
public class SnowWoman : JinModRelic
{
    private const int CardsDrawn = 1;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is not JinMod.JinModCode.Powers.FreezePower) return;
        if (amount <= 0) return;
        if (Owner?.Creature == null) return;
        if (power.Owner == Owner.Creature) return;
        if (power.Owner.IsDead) return;
        if (Owner is not { } player) return;

        Flash();
        await CardPileCmd.Draw(choiceContext, CardsDrawn, player);
    }
}
