using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 突晶击。1 费攻击，罕见。对所有敌人造成 8 点伤害；
/// 若本回合使角色获得过冰寒，则攻击 2(3) 次。
/// </summary>
public class CrystalStrike : JinModCard
{
    private const decimal DamagePerHit = 8m;

    public CrystalStrike() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    /// <summary>
    /// 条件满足时卡牌冒金光：本回合已经给过冰寒 → 突晶击会攻击 2(3) 次。
    /// 基类还会处理「当身 / 超载」的金光。
    /// </summary>
    protected override bool ShouldGlowGoldInternal
        => base.ShouldGlowGoldInternal
           || (Owner?.Creature?.HasPower<ChillGivenThisTurnPower>() ?? false);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(DamagePerHit, ValueProp.Move),
        new DynamicVar("Hits", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool chilledThisTurn = Owner.Creature.HasPower<ChillGivenThisTurnPower>();
        int hits = chilledThisTurn ? (int)DynamicVars["Hits"].BaseValue : 1;

        // 多段：合并成一个命令（和原版「焚烧」同写法），吃拇指夹这类改段数的效果
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitCount(hits)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
