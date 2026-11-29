using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 冰寒转化阶段（隐藏）。记录该角色已经触发过多少次冻结转化。
/// 冰寒阈值 = 2×人数 + 人数 × 本能力的层数。
///
/// 为什么要单独一个隐藏能力：冰寒本身降到 0 时会被自动移除，
/// 如果阶段记在冰寒上，就会丢失“阈值已经提高过”的状态。
///
/// 本能力层数一变（转化 +1、快速取消归零、控制台指令），就把阈值同步进
/// 冰寒能力的显示变量——否则状态栏的「达到 N 层时」会停在旧数字。
/// </summary>
public class ChillStagePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power == this)
        {
            ChillMechanics.SyncThreshold(Owner);
        }

        return Task.CompletedTask;
    }
}
