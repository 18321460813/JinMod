using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 斑鸠英雄（初始遗物）。每打出 4 张牌，获得 热气值25。
/// 计数每场战斗重新开始（战斗结束热气本身也会清空）。
/// </summary>
public class IkarugaHero : JinModRelic
{
    private const int CardsPerTrigger = 4;
    private const int HeatGained = 25;

    private int _cardsPlayedThisCombat;

    public override RelicRarity Rarity => RelicRarity.Starter;

    /// <summary>只在战斗内显示计数（和原版怀表一致：战斗外不显示数字）。</summary>
    public override bool ShowCounter => CombatManager.Instance.IsInProgress;

    /// <summary>已打出的牌数（0~3），满 4 就归零并获得热气。</summary>
    public override int DisplayAmount => _cardsPlayedThisCombat;

    /// <summary>先古版本：秩序之力。</summary>
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<OrderPower>();

    public override Task BeforeCombatStart()
    {
        _cardsPlayedThisCombat = 0;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        // 战斗结束归零（热气本身也不跨战斗，计数不能留到下一场）
        _cardsPlayedThisCombat = 0;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _cardsPlayedThisCombat++;
        if (_cardsPlayedThisCombat < CardsPerTrigger)
        {
            InvokeDisplayAmountChanged();
            return;
        }

        _cardsPlayedThisCombat = 0;
        InvokeDisplayAmountChanged();

        if (Owner?.Creature == null) return;
        await HeatMechanics.GainHeat(choiceContext, Owner.Creature, HeatGained);
    }
}
