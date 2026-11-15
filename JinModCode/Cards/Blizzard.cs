using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 吹雪。1 费攻击，普通。
/// 造成 9(11) 点伤害，目标敌人在本回合失去 2(3) 点力量（回合结束自动恢复）。
///
/// 「本回合失力」用游戏自带的临时力量机制（参照中立牌「黑暗镣铐」）：
/// BlizzardPower 继承 TemporaryStrengthPower 且 IsPositive = false，
/// 回合结束会把这份力量还回去。
/// </summary>
public class Blizzard : JinModCard
{
    public Blizzard() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9m, ValueProp.Move),
        new DynamicVar("StrengthLoss", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        await PowerCmd.Apply<BlizzardPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["StrengthLoss"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);              // 9 → 11
        DynamicVars["StrengthLoss"].UpgradeValueBy(1m);     // 2 → 3
    }
}
