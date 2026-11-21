using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 炼狱冰夜。3 费技能，稀有，消耗。
/// 热气值100：给予所有敌人 1 层冻结；将所有生命值不大于其最大生命值 1/3 的敌人的生命值变为 0。
/// 升级：获得保留。
///
/// 两段都在热气值 100 的门槛内（热气不足时连冻结也不给），顺序是「先集体冻结、再斩杀」。
/// </summary>
public class PurgatoryNight : JinModCard
{
    private const int HeatCost = 100;

    public PurgatoryNight() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [FreezeMechanics.CreateTip()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;
        if (CombatState == null) return;

        // 效果不在出牌瞬间结算，而是等演出演到收尾快结束的时候（回调里触发）
        async Task Effect()
        {
            // 先给所有敌人 1 层冻结
            foreach (var enemy in CombatState.Enemies.ToList())
            {
                if (enemy.IsDead) continue;

                await PowerCmd.Apply<FreezePower>(
                    choiceContext,
                    enemy,
                    1m,
                    Owner.Creature,
                    this);
            }

            // 再斩杀：生命值不大于其最大生命值的 1/3
            foreach (var enemy in CombatState.Enemies.ToList())
            {
                if (enemy.IsDead) continue;
                if (enemy.CurrentHp * 3 > enemy.MaxHp) continue;

                await CreatureCmd.Kill(enemy);
            }
        }

        await JinCinematics.PlayPurgatoryNightAsync(Owner.Creature, CombatState, Effect);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
