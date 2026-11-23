using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 秩序之力（斑鸠英雄 的先古版本）。
/// 每打出 2 张牌，获得 25 点热气。计数每场战斗重新开始。
/// 拾取时失去「斑鸠英雄」。
/// </summary>
public class OrderPower : JinModRelic
{
    private const int CardsPerTrigger = 2;
    private const int HeatGained = 25;

    private int _cardsPlayedThisCombat;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    /// <summary>只在战斗内显示计数（和原版怀表一致：战斗外不显示数字）。</summary>
    public override bool ShowCounter => CombatManager.Instance.IsInProgress;

    /// <summary>已打出的牌数（0~1），满 2 就归零并获得热气。</summary>
    public override int DisplayAmount => _cardsPlayedThisCombat;

    public override Task BeforeCombatStart()
    {
        _cardsPlayedThisCombat = 0;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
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

    public override async Task AfterObtained()
    {
        if (Owner == null) return;

        // 拾取时失去斑鸠英雄
        RelicModel? ikaruga = Owner.Relics
            .FirstOrDefault(r => r.Id.Entry.Equals("JINMOD-IKARUGA_HERO", StringComparison.OrdinalIgnoreCase));
        if (ikaruga != null)
        {
            await RelicCmd.Remove(ikaruga);
        }
    }
}
