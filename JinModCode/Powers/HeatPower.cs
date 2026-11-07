using MegaCrit.Sts2.Core.Entities.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 热气值。上限 100，显示在状态栏，战斗结束自然清空（能力本身不跨战斗）。
/// 某些牌在「热气值 N」条件下强制消耗 N 点，并触发后续效果。
/// </summary>
public class HeatPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
}
