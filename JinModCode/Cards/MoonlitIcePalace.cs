using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 月下冰楼。2 费攻击，罕见，消耗。
/// 超载：造成 6 点伤害 3(4) 次。每有一次攻击造成的伤害未被格挡，就给予 1 层冰寒。结束你的超载状态。
/// 不在超载状态时不产生任何效果。
///
/// 「未格挡的段数」不在 OnPlay 里数：
/// 拔刀格挡的额外伤害挂在 `AfterCardPlayed`，晚于本牌的 OnPlay，
/// 所以这里只登记这次出牌，真正的数段 + 给冰寒推迟到 `MoonlitSettlePower.AfterCardPlayedLate`，
/// 这样当身补的那几刀也会被算进去。
/// </summary>
public class MoonlitIcePalace : JinModCard
{
    private const decimal DamagePerHit = 6m;

    public MoonlitIcePalace() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [OverloadMechanics.CreateTip(), ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(DamagePerHit, ValueProp.Move),
        new DynamicVar("Hits", 3m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 不在超载状态：无效果
        if (!OverloadMechanics.IsOverloaded(Owner.Creature)) return;
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        int hits = (int)DynamicVars["Hits"].BaseValue;

        // 先登记：记下历史基线，稍后在 AfterCardPlayedLate 结算
        MoonlitSettlement.Register(cardPlay, this, cardPlay.Target);
        await PowerCmd.Apply<MoonlitSettlePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        // 多段：合并成一个命令（和原版「焚烧」同写法），吃拇指夹这类改段数的效果
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitCount(hits)
            .Execute(choiceContext);

        // 结束超载状态（顺序保持：先结算完卡牌本体，再结束超载）
        await OverloadMechanics.End(choiceContext, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
