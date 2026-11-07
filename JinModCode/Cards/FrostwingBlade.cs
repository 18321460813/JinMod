using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰翔剑。0 费，造成 4(6) 点伤害。
/// 超载：额外给予 1 层冰寒。
/// </summary>
public class FrostwingBlade : JinModCard
{
    public FrostwingBlade() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip(), ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];


    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        // 超载：追加冰寒
        if (OverloadMechanics.IsOverloaded(Owner.Creature))
        {
            await ChillMechanics.GainChill(choiceContext, cardPlay.Target, 1, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}
