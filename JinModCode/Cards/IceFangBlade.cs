using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冻牙冰刃。2 费攻击，罕见。
/// 热气值50：对所有敌人造成 16(20) 点伤害，给予所有敌人 2 层冰寒。
/// 超载：额外对一名随机敌人造成 1 点伤害 4 次。
/// </summary>
public class IceFangBlade : JinModCard
{
    private const int HeatCost = 50;
    private const int ChillLayers = 2;
    private const decimal OverloadDamage = 1m;
    private const int OverloadHits = 4;

    public IceFangBlade() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip(), ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    // 超载那段的伤害也用变量，卡面才会随力量/易伤变色
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(16m, ValueProp.Move),
        new DamageVar("OverloadDamage", OverloadDamage, ValueProp.Move),
        new DynamicVar("OverloadHits", OverloadHits),
    ];

    private static void PlayIceFangAnim(bool overloaded)
    {
        try { JinAnimatedBody.Active?.PlayIceFangBlade(overloaded); } catch { }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;
        if (CombatState == null) return;

        // 超载版动作要在出招前就判定好：触发超载 = 换一套更长的演出
        bool overloaded = OverloadMechanics.IsOverloaded(Owner.Creature);
        PlayIceFangAnim(overloaded);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .Execute(choiceContext);

        foreach (var enemy in CombatState.Enemies.Where(e => !e.IsDead).ToList())
        {
            await ChillMechanics.GainChill(choiceContext, enemy, ChillLayers, Owner.Creature, this);
        }

        if (!overloaded) return;

        int overloadHits = (int)DynamicVars["OverloadHits"].BaseValue;
        for (int i = 0; i < overloadHits; i++)
        {
            await DamageCmd.Attack(DynamicVars["OverloadDamage"].BaseValue)
                .FromCard(this, cardPlay)
                .TargetingRandomOpponents(CombatState)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}
