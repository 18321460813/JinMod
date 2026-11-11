using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 转祸为福。1 费能力，罕见。
/// 在你的回合开始时，你每有一种不同的负面效果，就获得 2(3) 点格挡。
/// （格挡不受敏捷、脆弱、勒紧影响）
/// </summary>
public class MisfortuneToFortune : JinModCard
{
    public MisfortuneToFortune() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<MisfortuneToFortunePower>(2m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<MisfortuneToFortunePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["MisfortuneToFortunePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["MisfortuneToFortunePower"].UpgradeValueBy(1m);
    }
}
