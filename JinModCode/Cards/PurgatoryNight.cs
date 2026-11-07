using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 炼狱冰夜。3 费技能，稀有，消耗。
/// 热气值100：将所有生命值不大于其最大生命值 1/3 的敌人的生命值变为 0。
/// </summary>
public class PurgatoryNight : JinModCard
{
    private const int HeatCost = 100;

    public PurgatoryNight() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;
        if (CombatState == null) return;

        foreach (var enemy in CombatState.Enemies.ToList())
        {
            if (enemy.IsDead) continue;

            // 生命值不大于其最大生命值的 1/3
            if (enemy.CurrentHp * 3 > enemy.MaxHp) continue;

            await CreatureCmd.Kill(enemy);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
