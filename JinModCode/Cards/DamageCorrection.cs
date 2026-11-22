using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 伤害修正。1 费能力，稀有。获得 5(7) 点力量；
/// 在你的回合内，你每打出一张牌，本回合就失去 1 点力量（回合结束时等量返还）。
/// </summary>
public class DamageCorrection : JinModCard
{
    public DamageCorrection() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(5m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 给力量
        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StrengthPower"].BaseValue,
            Owner.Creature,
            this);

        // 挂上负面效果（每出一张牌本回合 -1 力量，回合结束返还）
        await PowerCmd.Apply<DamageCorrectionPower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StrengthPower"].UpgradeValueBy(2m);
    }
}
