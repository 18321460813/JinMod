using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 突晶击。1 费攻击，罕见。对所有敌人造成 8(11) 点伤害。
/// 如果你在本回合中曾给予过冰寒，则造成双倍伤害。
///
/// 「双倍伤害」参考原版「哇 战锤」(WahHammer)：不走多段命中，而是覆盖
/// ModifyDamageMultiplicative 返回 2，伤害预览 / 正式结算 / 力量等修正都会自动吃到。
/// </summary>
public class CrystalStrike : JinModCard
{
    private const decimal DamagePerHit = 8m;

    public CrystalStrike() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    /// <summary>
    /// 条件满足时卡牌冒金光：本回合已经给过冰寒 → 突晶击会双倍伤害。
    /// 基类还会处理「当身 / 超载」的金光。
    /// </summary>
    protected override bool ShouldGlowGoldInternal
        => base.ShouldGlowGoldInternal
           || (Owner?.Creature?.HasPower<ChillGivenThisTurnPower>() ?? false);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(DamagePerHit, ValueProp.Move)];

    /// <summary>条件成立时伤害 ×2（和哇 战锤同一种写法）。</summary>
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource != this) return 1m;
        if (Owner?.Creature == null) return 1m;
        if (!Owner.Creature.HasPower<ChillGivenThisTurnPower>()) return 1m;
        return 2m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        // 8 → 11
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
