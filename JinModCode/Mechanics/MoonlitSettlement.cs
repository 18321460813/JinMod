using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 月下冰楼的「未格挡段数」结算登记处。
///
/// 为什么需要它：卡牌自己的 3(4) 段在 OnPlay 里结算，而拔刀格挡的额外伤害挂在
/// `AfterCardPlayed`（出牌完整结束后）——如果卡牌在 OnPlay 里就数段数，永远看不到当身补的那几刀。
///
/// 做法：
///   1. OnPlay 开始时登记（记下「当前战斗历史条数」当基线）
///   2. 真正数段数推迟到 `AfterCardPlayedLate`（在所有 AfterCardPlayed 之后）
///   3. 数法：取基线之后新增的 DamageReceivedEntry 里，CardSource == 这张牌 且 未格挡伤害 > 0 的条数
///
/// 因为拔刀格挡也是 `FromCard(这张牌)` 发的伤害，所以它的每一段都会被算进去。
/// </summary>
public static class MoonlitSettlement
{
    public sealed class Pending
    {
        public CardModel Card = null!;
        public Creature Target = null!;
        public int Baseline;
    }

    private static readonly Dictionary<CardPlay, Pending> PendingByPlay = new();

    public static void Register(CardPlay cardPlay, CardModel card, Creature target)
    {
        PendingByPlay[cardPlay] = new Pending
        {
            Card = card,
            Target = target,
            Baseline = EntryCount(),
        };
    }

    public static bool TryTake(CardPlay cardPlay, out Pending pending)
        => PendingByPlay.Remove(cardPlay, out pending!);

    public static bool Any => PendingByPlay.Count > 0;

    /// <summary>数这次出牌产生的「未格挡的伤害段数」（含拔刀格挡等出牌后补的伤害）。</summary>
    public static int CountUnblockedHits(Pending pending)
    {
        CombatHistory? history = CombatManager.Instance?.History;
        if (history == null) return 0;

        int index = 0;
        int hits = 0;

        foreach (CombatHistoryEntry entry in history.Entries)
        {
            index++;
            if (index <= pending.Baseline) continue;
            if (entry is not DamageReceivedEntry damage) continue;
            if (damage.CardSource != pending.Card) continue;
            if (damage.Result.UnblockedDamage > 0) hits++;
        }

        return hits;
    }

    public static void Clear() => PendingByPlay.Clear();

    private static int EntryCount()
    {
        CombatHistory? history = CombatManager.Instance?.History;
        return history == null ? 0 : history.Entries.Count();
    }
}
