using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 战！1(0) 费技能，稀有。保留，消耗。抽 10 张牌，消耗所有非攻击牌。
///
/// 消耗部分参考原版「重振精神」：取出全部非攻击牌再逐张消耗（先取快照，避免边遍历边改手牌）。
/// 注意这张牌自己也是「非攻击牌」，但它在打出时已经离开手牌，不会被自己消耗。
/// </summary>
public class Fight : JinModCard
{
    private const int DrawCount = 10;

    public Fight() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Draw", DrawCount)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Retain), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 抽 10 张
        await CardPileCmd.Draw(choiceContext, DynamicVars["Draw"].BaseValue, Owner);

        // 2. 消耗手牌里所有非攻击牌
        var hand = PileType.Hand.GetPile(Owner);
        if (hand == null) return;

        var toExhaust = hand.Cards.Where(c => c.Type != CardType.Attack).ToList();
        foreach (CardModel card in toExhaust)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        MainFile.Logger.Info($"[JinMod] 战！消耗了 {toExhaust.Count} 张非攻击牌");
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
