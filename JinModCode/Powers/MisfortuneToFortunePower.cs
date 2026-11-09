using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 转祸为福。在你的回合开始时，你每有一种不同的负面效果，就获得 N 点格挡。
///
/// 格挡走 ValueProp.Unpowered（和故障机器人的「冷却剂」、静默猎手的「余像」一样），
/// 不受敏捷、脆弱等影响。
/// </summary>
public class MisfortuneToFortunePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;
        if (Owner.Player == null) return;

        // 「不同种类」的负面效果：按能力类型去重（同一种叠多层只算一种）
        int distinctDebuffs = Owner.Powers
            .Where(p => p.Type == PowerType.Debuff)
            .Select(p => p.GetType())
            .Distinct()
            .Count();

        if (distinctDebuffs <= 0) return;

        Flash();

        // Unpowered：不吃敏捷/脆弱等增减益
        await CreatureCmd.GainBlock(Owner, distinctDebuffs * Amount, ValueProp.Unpowered, null);
    }
}
