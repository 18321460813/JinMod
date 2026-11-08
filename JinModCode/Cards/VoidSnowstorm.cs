using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 虚空刃雪风。3(2) 费，稀有攻击，消耗。
///
/// 热气值50：消耗 50 点热气值，获得 1 层无实体。
/// 热气值50 + 当身：额外对所有敌人造成 15 点伤害。
/// 热气值50 + 当身 + 超载：额外对所有敌人造成 1 点伤害 4 次。
///
/// 热气值不足时整张牌不产生任何效果（这是设计上「热值门槛」的含义）。
/// </summary>
public class VoidSnowstorm : JinModCard
{
    private const int HeatCost = 50;
    private const decimal BigDamage = 15m;
    private const decimal SmallDamage = 1m;
    private const int SmallHits = 4;

    public VoidSnowstorm() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // 用变量而不是写死数字，卡面才会随力量/易伤变色（和普通伤害一样）
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar("BigDamage", BigDamage, ValueProp.Move),
        new DamageVar("SmallDamage", SmallDamage, ValueProp.Move),
        new DynamicVar("SmallHits", SmallHits),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 热气值25：不够就什么也不发生
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;

        // 无实体
        await PowerCmd.Apply<IntangiblePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        if (!StanceMechanics.IsActive(CombatState)) return;

        // 当身：额外 15 点群体伤害
        await DamageCmd.Attack(DynamicVars["BigDamage"].BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .Execute(choiceContext);

        if (!OverloadMechanics.IsOverloaded(Owner.Creature)) return;

        // 当身 + 超载：额外 4 段 1 点群体伤害（叠加）
        int hits = (int)DynamicVars["SmallHits"].BaseValue;
        for (int i = 0; i < hits; i++)
        {
            await DamageCmd.Attack(DynamicVars["SmallDamage"].BaseValue)
                .FromCard(this, cardPlay)
                .TargetingAllOpponents(CombatState!)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
