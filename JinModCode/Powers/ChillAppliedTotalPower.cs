using MegaCrit.Sts2.Core.Entities.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 「本场战斗累计被施加过多少层冰寒」（隐藏）。挂在被施加冰寒的敌人身上。
/// 冰翼月鸣用它计算额外伤害次数。
/// 注意：这里记录的是累计施加量，包含已经被转化消耗掉的冰寒。
/// </summary>
public class ChillAppliedTotalPower : JinModPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;
}
