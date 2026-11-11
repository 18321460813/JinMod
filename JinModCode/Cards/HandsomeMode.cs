using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 帅气模式。1 费能力，罕见。
///
/// 将本场战斗中你所有名字里含「打击」的牌（手牌 / 抽牌堆 / 弃牌堆 / 消耗堆）
/// 变成随机的攻击牌，然后自己获得 2 层虚弱。
/// 升级：变成随机的**升级过**的攻击牌，虚弱层数不变。
///
/// 「随机的攻击牌」只从琴恩自己的卡池里抽（含各稀有度），不会塞进别角色的牌。
/// 名字判定同时认「打击」和「Strike」，这样中英文卡面都能正确命中。
/// </summary>
public class HandsomeMode : JinModCard
{
    private const int WeakLayers = 2;

    public HandsomeMode() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner is not { } owner) return;
        if (owner.PlayerCombatState is not { } combatState) return;

        // 1. 收集本场战斗里名字含「打击」的牌（不算正在打出的牌堆）
        List<CardModel> targets = [];
        foreach (CardPile pile in combatState.AllPiles)
        {
            if (pile.Type is not (PileType.Hand or PileType.Draw or PileType.Discard or PileType.Exhaust)) continue;

            foreach (CardModel card in pile.Cards)
            {
                // 永恒等不可变换的牌不能丢给 CardCmd.Transform，会抛异常
                if (card.IsTransformable && IsStrikeNamed(card)) targets.Add(card);
            }
        }

        // 2. 备选池：琴恩自己的攻击牌
        List<CardModel> options = owner.Character.CardPool.AllCards
            .Where(c => c.Type == CardType.Attack)
            .ToList();

        if (targets.Count > 0 && options.Count > 0)
        {
            List<CardTransformation> transformations =
                targets.Select(t => new CardTransformation(t, options)).ToList();

            IEnumerable<CardPileAddResult> results =
                await CardCmd.Transform(transformations, owner.RunState.Rng.Shuffle);

            if (IsUpgraded)
            {
                foreach (CardPileAddResult result in results)
                {
                    if (result.success && result.cardAdded != null && !result.cardAdded.IsUpgraded)
                    {
                        CardCmd.Upgrade(result.cardAdded);
                    }
                }
            }
        }

        // 3. 自己吃 2 层虚弱
        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            owner.Creature,
            WeakLayers,
            owner.Creature,
            this);
    }

    /// <summary>
    /// 设计上说的是「名字中含有『打击』」，所以按标题判定，不按 CardTag.Strike。
    /// 中英文各认一个关键词。
    /// </summary>
    private static bool IsStrikeNamed(CardModel card)
    {
        string title = card.Title;
        return title.Contains("打击", StringComparison.Ordinal)
            || title.Contains("Strike", StringComparison.OrdinalIgnoreCase);
    }
}
