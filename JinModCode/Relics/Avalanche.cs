using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 雪崩（罕见遗物）。每场战斗中你首次打出 7 张攻击牌时，给予所有敌人 1 层冰寒。
///
/// 计数在每场战斗开始时清零，只触发一次。
/// </summary>
public class Avalanche : JinModRelic
{
    private const int AttacksNeeded = 7;

    private int _attacksThisCombat;
    private bool _triggeredThisCombat;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override Task BeforeCombatStart()
    {
        _attacksThisCombat = 0;
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_triggeredThisCombat) return;
        if (cardPlay.Card.Type != CardType.Attack) return;
        if (Owner?.Creature?.CombatState == null) return;
        if (cardPlay.Card.Owner != Owner) return;

        _attacksThisCombat++;
        if (_attacksThisCombat < AttacksNeeded) return;

        _triggeredThisCombat = true;
        Flash();

        foreach (var enemy in Owner.Creature.CombatState.Enemies.Where(e => !e.IsDead).ToList())
        {
            await ChillMechanics.GainChill(choiceContext, enemy, 1, Owner.Creature, null);
        }
    }
}
