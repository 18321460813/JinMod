using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 拔刀格挡赋予的能力：你的攻击牌获得「当身：额外对随机敌人造成 4 点伤害 1 次」。
///
/// 当身是全局条件（存在敌人意图为攻击），所以这里在每次出牌后检查：
/// 打出的是一张攻击牌、且当身条件成立 → 对随机敌人造成伤害。
///
/// 层数 = 额外次数：打出 X 张拔刀格挡，就变成「4 点伤害 X 次」。
///
/// **用 WithHitCount 合并成一个多段命令**（而不是循环发 X 个单段命令），这样：
///   · 多段命令能被「拇指夹」这类改 hitCount 的遗物看到（hitCount = X → X+1）
///   · 每一段仍然在结算前重新取随机目标（AttackCommand 内部循环里 GetPossibleTargets 每段重算）
///   · 伤害来源仍是这张攻击牌（CardSource = 该牌），所以月下冰楼在 AfterCardPlayedLate
///     统计未格挡段数时，会把这几段算进去
/// 伤害类型为 Move（正常攻击伤害），因此吃力量、易伤、附魔等增幅。
/// </summary>
public class BladeDrawGuardPower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar("StanceDamage", 4m, ValueProp.Move)];

    /// <summary>由施加它的卡牌写入（固定 4）。</summary>
    public void SetDamage(decimal value)
    {
        var v = DynamicVars["StanceDamage"];
        if (v != null) v.BaseValue = value;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card == null) return;
        if (cardPlay.Card.Type != CardType.Attack) return;
        if (Owner.CombatState == null) return;
        if (!StanceMechanics.IsActive(Owner.CombatState)) return;

        decimal damage = DynamicVars["StanceDamage"].BaseValue;
        int hits = Math.Max(1, Amount);

        Flash();

        // 合并成一个多段命令：hitCount = hits（>=2 时才会被拇指夹 +1）
        await DamageCmd.Attack(damage)
            .FromCard(cardPlay.Card, cardPlay)
            .TargetingRandomOpponents(Owner.CombatState)
            .WithHitCount(hits)
            .Execute(choiceContext);
    }
}
