using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 秩序之力（须佐之男 的先古版本）。
/// 每打出 2 张牌，获得 25 点热气。计数每场战斗重新开始。
/// 拾取时失去「须佐之男」。
/// </summary>
public class OrderPower : JinModRelic
{
    private const int CardsPerTrigger = 2;
    private const int HeatGained = 25;

    private int _cardsPlayedThisCombat;

    public override RelicRarity Rarity => RelicRarity.Ancient;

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

    public override async Task AfterObtained()
    {
        if (Owner == null) return;

        // 拾取时失去须佐之男
        RelicModel? suzanoo = Owner.Relics
            .FirstOrDefault(r => r.Id.Entry.Equals("JINMOD-SUZANOO", StringComparison.OrdinalIgnoreCase));
        if (suzanoo != null)
        {
            await RelicCmd.Remove(suzanoo);
        }
    }
}
