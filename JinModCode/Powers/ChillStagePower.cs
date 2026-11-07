using MegaCrit.Sts2.Core.Entities.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 冰寒转化阶段（隐藏）。记录该角色已经触发过多少次冻结转化。
/// 冰寒阈值 = 2 + 本能力的层数。
///
/// 为什么要单独一个隐藏能力：冰寒本身降到 0 时会被自动移除，
/// 如果阶段记在冰寒上，就会丢失“阈值已经提高过”的状态。
/// </summary>
public class ChillStagePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;
}
