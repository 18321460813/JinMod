using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰翼月鸣。1 费攻击，稀有，保留。
/// 热气值 50：造成 8(11) 点伤害。
/// 本场战斗中，对该敌人每累计施加过 1 层冰寒，额外造成 1 次伤害。
/// </summary>
public class IceWingMoonCry : JinModCard
{
    private const int HeatCost = 50;

    public IceWingMoonCry() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        // 本场战斗对该目标累计施加的冰寒层数 → 额外伤害次数
        int extraHits = cardPlay.Target.GetPowerAmount<ChillAppliedTotalPower>();
        int hits = 1 + Math.Max(0, extraHits);

        // 每一刀单独结算：伤害打在「刀锋到身上」的那一刻（演出里回调）
        async Task Hit(int index)
        {
            try { JinAnimatedBody.Active?.SuppressGenericAttack(0.4f); } catch { }

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .Execute(choiceContext);
        }

        await JinCinematics.PlayIceWingAsync(Owner.Creature, CombatState, cardPlay.Target, hits, Hit);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
