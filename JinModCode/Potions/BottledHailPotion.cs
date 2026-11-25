using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Cards;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Potions;

/// <summary>
/// 瓶装冰雹。稀有药水。
/// 将 2 张「冰花+」加入你的手牌。
///
/// 参考原版静默猎手的「狡诈药水」（CunningPotion）：
/// 先批量造牌进手牌，再逐张升级。
/// </summary>
public class BottledHailPotion : JinModPotion
{
    private const int Blossoms = 2;

    public override PotionRarity Rarity => PotionRarity.Rare;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<IceBlossom>(upgrade: true)];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (Owner == null) return;

        for (int i = 0; i < Blossoms; i++)
        {
            await JinCards.AddToHand<IceBlossom>(choiceContext, Owner, upgraded: true);
        }
    }
}
