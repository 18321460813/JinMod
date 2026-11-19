using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 温度计（商店遗物）。有冰寒状态的敌人造成的伤害降低 15%。
///
/// 用 ModifyDamageMultiplicative：只对「敌人 → 玩家」的伤害生效，
/// 且要求那名敌人身上还有冰寒层数（冰寒被转化清空后就失效）。
/// </summary>
public class Thermometer : JinModRelic
{
    private const decimal DamageMultiplier = 0.85m;

    public override RelicRarity Rarity => RelicRarity.Shop;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (Owner?.Creature == null) return 1m;
        if (target != Owner.Creature) return 1m;          // 只减玩家受到的伤害
        if (dealer == null || dealer == Owner.Creature) return 1m;
        if (dealer.HasPower<ChillPower>() == false) return 1m;
        if (dealer.GetPowerAmount<ChillPower>() <= 0) return 1m;

        return DamageMultiplier;
    }
}
