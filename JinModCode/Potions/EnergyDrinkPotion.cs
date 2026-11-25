using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Potions;

/// <summary>
/// 功能饮料。罕见药水。
/// 进入超载状态 3 回合。
///
/// 注意：不是简单加 3 层超载 —— 没有超载时走 OverloadMechanics.Enter（会额外获得 +2 力量），
/// 已经在超载时只延长 3 回合（Enter 内部就是「已有超载 → 只叠加回合数」）。
/// </summary>
public class EnergyDrinkPotion : JinModPotion
{
    private const int Turns = 3;

    public override PotionRarity Rarity => PotionRarity.Uncommon;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    public override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip()];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (Owner?.Creature == null) return;

        await OverloadMechanics.Enter(choiceContext, Owner.Creature, Turns);
    }
}
