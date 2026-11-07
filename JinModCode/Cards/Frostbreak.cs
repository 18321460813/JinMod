using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰天断华。0 费技能，罕见，消耗。
/// 热气值25：去除一名敌人所有格挡，给予 1(2) 层冰寒和 1(2) 层易伤。
/// </summary>
public class Frostbreak : JinModCard
{
    private const int HeatCost = 25;

    public Frostbreak() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ChillPower>(1m),
        new PowerVar<VulnerablePower>(1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 热气值不够就什么也不发生
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;

        // 去除该敌人所有格挡
        if (cardPlay.Target.Block > 0)
        {
            await CreatureCmd.LoseBlock(choiceContext, cardPlay.Target, cardPlay.Target.Block, Owner.Creature);
        }

        await ChillMechanics.GainChill(
            choiceContext,
            cardPlay.Target,
            (int)DynamicVars["ChillPower"].BaseValue,
            Owner.Creature,
            this);

        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["VulnerablePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ChillPower"].UpgradeValueBy(1m);
        DynamicVars["VulnerablePower"].UpgradeValueBy(1m);
    }
}
