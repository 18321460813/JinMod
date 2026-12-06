using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 复读的 buff：层数 = 剩余回合数。期间你打出的牌不进弃牌堆，而是进抽牌堆顶端。
///
/// 改去向的做法照抄原版「回弹」(ReboundPower)：覆盖 ModifyCardPlayResultLocation，
/// 只把「原本要进弃牌堆」的牌改成「进抽牌堆顶」——
///   · 消耗牌仍然消耗（去向是 Exhaust，不动）
///   · 能力牌仍然消失（去向是 None，不动）
/// 「复读」自己也算「你打出的牌」：buff 已存在时打出第二张复读，它同样进抽牌堆顶。
/// 每回合结束减 1 层（和超载一样），减到 0 自动移除。
/// </summary>
public class RereadPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation location)
    {
        if (card.Owner?.Creature != Owner) return location;
        if (location.pileType != PileType.Discard) return location;

        location.pileType = PileType.Draw;
        location.position = CardPilePosition.Top;
        return location;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;

        await PowerCmd.Decrement(this);
    }
}
