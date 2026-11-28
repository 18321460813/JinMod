using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 放帧（原「网络延迟」）。1 费技能，罕见。
/// 在本回合保留你的手牌。在下回合，抽 1 张牌并获得 1(2) 点能量。
///
/// 参考原版「汇流」（Convergence）：RetainHandPower + 下回合能量；
/// 抽牌用原版「放松」（Relax）那套 DrawCardsNextTurnPower。
/// </summary>
public class NetworkLag : JinModCard
{
    private const int CardsNextTurn = 1;

    public NetworkLag() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Retain), HoverTipFactory.ForEnergy(this)];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(1), new DynamicVar("Cards", CardsNextTurn)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 本回合保留手牌
        await PowerCmd.Apply<RetainHandPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        // 下回合抽 1 张
        await PowerCmd.Apply<DrawCardsNextTurnPower>(
            choiceContext, Owner.Creature, DynamicVars["Cards"].BaseValue, Owner.Creature, this);

        // 下回合获得能量
        await PowerCmd.Apply<EnergyNextTurnPower>(
            choiceContext, Owner.Creature, DynamicVars.Energy.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1m);
    }
}
