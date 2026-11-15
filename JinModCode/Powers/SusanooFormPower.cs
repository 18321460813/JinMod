using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 须佐形态。琴恩的「形态牌」，对标铁甲战士的恶魔形态 / 缺陷的回响形态。
///
/// 效果（由 OverloadMechanics / HeatMechanics 的判定入口统一生效）：
///   · 你使用攻击牌时，「超载：」段落无条件触发（无视当前是否真的处于超载状态）
///   · 你使用攻击牌时，「热气值N：」段落无条件触发，且**不消耗**热气值
///
/// 因为判定写在了两个机制入口里，所以不需要每张牌单独改逻辑；
/// 视觉上也被当作真超载处理（观感一致）。
/// </summary>
public class SusanooFormPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [OverloadMechanics.CreateTip(), HeatMechanics.CreateTip()];
}
