using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰刹翔。0 费技能，普通。
/// （热气值25：添加 1 张「冰花」到你的手牌）
///
/// 升级：添加的是「冰花+」。
/// 注意它是**技能**，所以须佐形态（只对攻击牌免热气）不会给它免费。
/// </summary>
public class FrostFlash : JinModCard
{
    private const int HeatCost = 25;

    public FrostFlash() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HeatMechanics.CreateTip(), HoverTipFactory.FromCard<IceBlossom>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;

        await JinCards.AddToHand<IceBlossom>(choiceContext, Owner, IsUpgraded);
    }

    protected override void OnUpgrade()
    {
        // 升级只影响给的冰花是不是升级版，不需要改数值
    }
}
