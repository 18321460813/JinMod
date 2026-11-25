using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Potions;

/// <summary>
/// 魔素药水。普通药水。
/// 获得 100 点热气值 —— 不会超过上限（HeatMechanics.GainHeat 内部已截断到 MaxHeat）。
/// </summary>
public class MagicEssencePotion : JinModPotion
{
    private const int HeatGain = 100;

    public override PotionRarity Rarity => PotionRarity.Common;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    public override IEnumerable<IHoverTip> ExtraHoverTips => [HeatMechanics.CreateTip()];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (Owner?.Creature == null) return;

        await HeatMechanics.GainHeat(choiceContext, Owner.Creature, HeatGain);
    }
}
