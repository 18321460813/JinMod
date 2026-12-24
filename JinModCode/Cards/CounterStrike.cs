using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 打康。1 费攻击，普通。
/// 造成 8(9) 点伤害。（当身：在本回合获得 4(5) 点力量）
///
/// 临时力量的逻辑参考铁甲战士的「预备打击」(SetupStrike)：
/// 用 TemporaryStrengthPower 的派生 CounterStrikePower，回合结束自动扣回。
/// </summary>
public class CounterStrike : JinModCard
{
    public CounterStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [StanceMechanics.CreateTip(), HoverTipFactory.FromPower<StrengthPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new PowerVar<StrengthPower>(4m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        if (!StanceMechanics.IsActive(CombatState)) return;

        await PowerCmd.Apply<CounterStrikePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars.Strength.BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 8 → 9
        DynamicVars.Damage.UpgradeValueBy(1m);
        // 4 → 5
        DynamicVars.Strength.UpgradeValueBy(1m);
    }
}
