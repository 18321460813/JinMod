using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 超级强的超载绝刀（先古版本，由「古老牙齿」把超载绝刀转化而来）。
/// 0 费，固有 + 保留 + 消耗。进入超载状态 3(4) 回合，抽 3(4) 张牌。
/// </summary>
public class SuperOverloadBlade : JinModCard
{
    public SuperOverloadBlade() : base(0, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Innate, CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<OverloadPower>(3m), new CardsVar(3)];

    private static void PlayOverloadAnim()
    {
        try { JinAnimatedBody.Active?.PlayOverload(); } catch { }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        PlayOverloadAnim();

        await OverloadMechanics.Enter(
            choiceContext,
            Owner.Creature,
            (int)DynamicVars["OverloadPower"].BaseValue,
            this);

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["OverloadPower"].UpgradeValueBy(1m);
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
