using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 须佐之男（初始遗物）。每打出 4 张牌，获得 热气值25。
/// 计数每场战斗重新开始（战斗结束热气本身也会清空）。
/// </summary>
public class Suzanoo : JinModRelic
{
    private const int CardsPerTrigger = 4;
    private const int HeatGained = 25;

    private int _cardsPlayedThisCombat;

    public override RelicRarity Rarity => RelicRarity.Starter;

    /// <summary>先古版本：秩序之力。</summary>
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<OrderPower>();

    public override Task BeforeCombatStart()
    {
        _cardsPlayedThisCombat = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _cardsPlayedThisCombat++;
        if (_cardsPlayedThisCombat < CardsPerTrigger) return;

        _cardsPlayedThisCombat = 0;

        if (Owner?.Creature == null) return;
        await HeatMechanics.GainHeat(choiceContext, Owner.Creature, HeatGained);
    }
}
