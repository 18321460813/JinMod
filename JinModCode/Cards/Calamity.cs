using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using BaseLib.Utils;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 灾难。0 费诅咒，消耗。
/// 随机造成 1 点伤害 9 次（**目标包括你自己**）。
///
/// 和其它诅咒不同，这张是可以打出的：结算完自己就消耗掉。
/// 伤害是「玩家造成」——正常吃力量 / 易伤（用 ValueProp.Move，不加 Unpowered）。
/// 对比原版「灼伤」：那是「卡牌造成伤害」，才用 Unpowered 不吃力量。
///
/// 池子：直接挂到原版 CurseCardPool —— 「厄运扳机」以及所有原版随机诅咒效果都能抽到它。
/// </summary>
[Pool(typeof(CurseCardPool))]
public class Calamity : JinModCard
{
    private const int Hits = 9;
    private const decimal HitDamage = 1m;

    public Calamity() : base(0, CardType.Curse, CardRarity.Curse, TargetType.None)
    {
    }

    /// <summary>诅咒不能升级。</summary>
    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(HitDamage, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        for (int i = 0; i < Hits; i++)
        {
            // 每次重新取存活生物（可能刚有敌人被打死），目标含玩家自己
            List<Creature> alive = CombatState!.Creatures.Where(c => !c.IsDead).ToList();
            if (alive.Count == 0) return;

            Creature? target = Owner.RunState.Rng.CombatTargets.NextItem(alive);
            if (target == null) continue;

            await DamageCmd.Attack(HitDamage)
                .FromCard(this, cardPlay)
                .Targeting(target)
                .Execute(choiceContext);
        }
    }
}
