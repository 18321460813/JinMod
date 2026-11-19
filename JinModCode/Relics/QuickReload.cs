using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 快速填装（普通遗物）。每场战斗开始时，获得 25 点热气值。
/// 参考原版「灯笼」这类「战斗开始给资源」的遗物写法：BeforeCombatStart。
/// </summary>
public class QuickReload : JinModRelic
{
    private const int HeatGained = 25;

    public override RelicRarity Rarity => RelicRarity.Common;

    public override async Task BeforeCombatStart()
    {
        if (Owner?.Creature == null) return;

        await HeatMechanics.GainHeat(null!, Owner.Creature, HeatGained);
    }
}
