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
/// 雪华尘。1 费攻击，罕见（单体）。
/// 造成 5(8) 点伤害。如果敌人有冰寒状态或冻结状态，获得 1 点能量并抽 1 张牌。
///
/// 判定：目标身上冰寒层数 ≥ 1，或冻结层数 ≥ 1（任一满足即触发，只触发一次）。
/// 升级只把伤害 5 → 8，能量与抽牌固定 1。
/// </summary>
public class SnowflakeDust : JinModCard
{
    public SnowflakeDust() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        bool hasChill = cardPlay.Target.GetPowerAmount<ChillPower>() > 0;
        bool hasFreeze = cardPlay.Target.GetPowerAmount<FreezePower>() > 0;
        if (!hasChill && !hasFreeze) return;

        await PlayerCmd.GainEnergy(1m, Owner);
        await CardPileCmd.Draw(choiceContext, 1m, Owner);
    }

    protected override void OnUpgrade()
    {
        // 5 → 8
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
