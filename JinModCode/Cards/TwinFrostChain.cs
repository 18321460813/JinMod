using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰连双。1 费攻击，罕见。保留。
///
/// 热气值25：造成 3 点伤害 2 次，给予 1 层冰寒；热气值不足 25 时整张牌不产生任何效果。
/// 每当这张牌被保留时，它在**本场战斗**的伤害永久 +3（升级后 +5），每段伤害都吃这个加成。
/// 「被保留时增伤」这一步不看热气值 —— 不花热气也会照常累积。
/// </summary>
public class TwinFrostChain : JinModCard
{
    private const int HeatCost = 25;
    private const int Hits = 2;

    public TwinFrostChain() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3m, ValueProp.Move),
        new DynamicVar("RetainIncrease", 3m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 门槛在前：热气不足 25 → 连伤害都不产生
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;

        for (int i = 0; i < Hits; i++)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .Execute(choiceContext);
        }

        await ChillMechanics.GainChill(choiceContext, cardPlay.Target, 1, Owner.Creature, this);
    }

    /// <summary>
    /// 回合结束时手牌结算完会触发 AfterFlush，retainedCards 里就是被保留下来的牌。
    /// 只要这张牌自己被保留，就永久加伤（本场战斗有效，换战斗时牌是新建实例，自然重置）。
    /// </summary>
    public override Task AfterFlush(
        PlayerChoiceContext choiceContext,
        Player player,
        IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        if (player == Owner && retainedCards.Contains(this))
        {
            DynamicVars.Damage.BaseValue += DynamicVars["RetainIncrease"].BaseValue;

            // 手上的卡面数字要跟着变，否则玩家看不出涨了多少
            try
            {
                NCard.FindOnTable(this, null)?.UpdateVisuals(PileType.Hand, CardPreviewMode.Normal);
            }
            catch
            {
                // 界面刷新失败不影响数值
            }
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        // 升级只提高「每次被保留时的增伤」：3 → 5
        DynamicVars["RetainIncrease"].UpgradeValueBy(2m);
    }
}
