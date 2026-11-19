using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 无伤奖励（稀有遗物）。战斗结束时，如果你没有受到伤害，获得 30 金币。
///
/// 「受到伤害」按**未格挡的伤害**算：格挡住的攻击不算受伤。
/// 每场战斗开始清零标记，结算时给钱并清标记。
/// </summary>
public class FlawlessReward : JinModRelic
{
    private const int GoldReward = 30;

    private bool _tookDamageThisCombat;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task BeforeCombatStart()
    {
        _tookDamageThisCombat = false;
        return Task.CompletedTask;
    }

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (Owner?.Creature == null) return Task.CompletedTask;
        if (target != Owner.Creature) return Task.CompletedTask;
        if (result.UnblockedDamage <= 0) return Task.CompletedTask;

        _tookDamageThisCombat = true;
        return Task.CompletedTask;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (_tookDamageThisCombat) return;
        if (Owner is not { } player) return;

        Flash();
        await PlayerCmd.GainGold(GoldReward, player);
    }
}
