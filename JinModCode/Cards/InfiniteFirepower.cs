using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 无限火力。1 费能力，稀有。
/// 当一名敌人被冻结时，获得 1(2) 点能量。
///
/// 没有「每回合一次」限制：一回合冻住多个敌人就回多次能量。
/// </summary>
public class InfiniteFirepower : JinModCard
{
    private const string EnergyKey = "Energy";

    public InfiniteFirepower() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [FreezeMechanics.CreateTip(), ChillMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(EnergyKey, 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<InfiniteFirepowerPower>(
            choiceContext, Owner.Creature, DynamicVars[EnergyKey].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 1 → 2 点能量
        DynamicVars[EnergyKey].UpgradeValueBy(1m);
    }
}
