using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 月下冰楼。2 费攻击，罕见，消耗。
/// 超载：造成 6 点伤害 3(4) 次；每有一段伤害未被格挡，就给予 1 层冰寒。然后结束超载状态。
/// 不在超载状态时不产生任何效果。
/// </summary>
public class MoonlitIcePalace : JinModCard
{
    private const decimal DamagePerHit = 6m;

    public MoonlitIcePalace() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [OverloadMechanics.CreateTip(), ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(DamagePerHit, ValueProp.Move),
        new DynamicVar("Hits", 3m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 不在超载状态：无效果
        if (!OverloadMechanics.IsOverloaded(Owner.Creature)) return;
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        int hits = (int)DynamicVars["Hits"].BaseValue;
        int unblockedHits = 0;

        for (int i = 0; i < hits; i++)
        {
            AttackCommand cmd = DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target);

            await cmd.Execute(choiceContext);

            foreach (var results in cmd.Results)
            {
                foreach (var result in results)
                {
                    if (result.UnblockedDamage > 0) unblockedHits++;
                }
            }
        }

        if (unblockedHits > 0)
        {
            // 逐次给予：一次 1 层，重复 N 次。
            // （一次性给 N 层会在达到阈值时转化并把多余层数清空，结果不对）
            for (int i = 0; i < unblockedHits; i++)
            {
                await ChillMechanics.GainChill(choiceContext, cardPlay.Target, 1, Owner.Creature, this);
            }
        }

        // 结束超载状态
        await OverloadMechanics.End(choiceContext, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
