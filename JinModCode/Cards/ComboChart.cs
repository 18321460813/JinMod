using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 连招表。1 费技能，罕见。
/// 抽牌直到你的手牌有 3(4) 张攻击牌。
/// 手上已经够数就一张都不抽；抽牌堆抽空、或手牌抽满都直接停。
/// </summary>
public class ComboChart : JinModCard
{
    public ComboChart() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hand = PileType.Hand.GetPile(Owner);
        if (hand == null) return;

        int target = (int)DynamicVars.Cards.BaseValue;

        while (CountAttacks(hand) < target)
        {
            // 抽不到（抽牌堆空 / 手牌满）就直接停下，避免死循环
            CardModel? drawn = await CardPileCmd.Draw(choiceContext, Owner);
            if (drawn == null) break;
        }
    }

    private static int CountAttacks(CardPile hand) =>
        hand.Cards.Count(c => c.Type == CardType.Attack);

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
