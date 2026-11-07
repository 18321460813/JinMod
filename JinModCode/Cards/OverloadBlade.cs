using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 超载绝刀（初始）。0 费，保留 + 消耗。进入超载状态 2 回合，升级后 3 回合。
/// </summary>
public class OverloadBlade : JinModCard
{
    public OverloadBlade() : base(0, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<OverloadPower>(2m)];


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
    }

    protected override void OnUpgrade()
    {
        DynamicVars["OverloadPower"].UpgradeValueBy(1m);
    }
}
