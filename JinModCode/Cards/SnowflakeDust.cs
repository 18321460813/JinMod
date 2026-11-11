using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 雪华尘。X 费攻击，罕见。
/// 造成 2 点伤害，共 3X(4X) 次。
/// 若目标有冻结，每次伤害 +2。
/// 升级只提高「每点能量几次」，伤害固定 2。
/// </summary>
public class SnowflakeDust : JinModCard
{
    private const decimal FrozenBonus = 2m;

    public SnowflakeDust() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(2m, ValueProp.Move),
        new DynamicVar("HitsPerEnergy", 3m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        int x = ResolveEnergyXValue();
        if (x <= 0) return;

        decimal damage = DynamicVars.Damage.BaseValue;
        if (cardPlay.Target.HasPower<FreezePower>())
        {
            damage += FrozenBonus;
        }

        int hits = (int)DynamicVars["HitsPerEnergy"].BaseValue * x;
        for (int i = 0; i < hits; i++)
        {
            await DamageCmd.Attack(damage)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        // 3X → 4X
        DynamicVars["HitsPerEnergy"].UpgradeValueBy(1m);
    }
}
