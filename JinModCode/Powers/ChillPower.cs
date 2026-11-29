using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 冰寒。累积层数，达到阈值时转化为「冻结」。
///
/// 关键：转化逻辑写在 AfterPowerAmountChanged 里，所以**任何**增加冰寒的来源
/// （卡牌、遗物、控制台指令、其它 mod）都会正确地触发转化。
///
/// 规则：层数达到阈值 → 给予 1 层冻结 → 清空全部冰寒层数 → 该敌人阈值提高。
/// 阈值 = 2×人数 + 人数×已转化次数，每个敌人各自独立（存在该生物的 ChillStagePower 上）。
/// </summary>
public class ChillPower : JinModPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>
    /// 阈值（显示用）。真正计算在 ChillMechanics.GetThreshold：
    /// 基础 = 2 × 人数，每次冻结 + 人数。这里给 2 只是初始占位值，
    /// 每次层数变化都会由 SyncThreshold 覆盖。
    /// </summary>
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Threshold", 2m)];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power != this) return;      // 只关心冰寒自己的层数变化
        if (amount <= 0) return;        // 只在增加时检查

        // 把当前阈值写进描述变量，悬浮提示才能显示正确数字
        ChillMechanics.SyncThreshold(Owner);
        int threshold = ChillMechanics.GetThreshold(Owner);

        if (Amount < threshold) return;   // 还没到阈值，只累积

        // 先尝试给予冻结；被人工制品拦下时不消耗冰寒
        var freeze = await PowerCmd.Apply<FreezePower>(choiceContext, Owner, 1, applier, cardSource);
        if (freeze == null) return;

        // 清空该敌人身上全部冰寒层数
        await PowerCmd.Remove(this);

        // 该敌人的阈值提高（单人 +1，多人 +人数）
        await PowerCmd.Apply<ChillStagePower>(choiceContext, Owner, 1, applier, cardSource, silent: true);
    }
}
