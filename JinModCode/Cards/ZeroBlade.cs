using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 零刀。1 费，给予目标 1 层冰寒，抽 1 张牌；升级后抽 2 张牌。
/// </summary>
public class ZeroBlade : JinModCard
{
    public ZeroBlade() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    // 新增：抽牌数是一个「数值」，声明在这里，描述里的 {Cards:diff()} 才能显示
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 先给冰寒
        await ChillMechanics.GainChill(choiceContext, cardPlay.Target, 1, Owner.Creature, this);

        // 再抽牌
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        // 原来是升级降费，改成升级多抽 1 张
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
