using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 积雪。0 费技能，罕见，消耗。
/// 给予所有敌人 1 层冰寒，再给予随机 1 名敌人 1 层滑溜。升级：去掉消耗。
///
/// 冰寒走本模组的 ChillMechanics.GainChill（会触发寒潮等联动、并计入冰翼月鸣的累计层数）；
/// 滑溜是原版能力 SlipperyPower（下次失去生命值时只失去 1 点）。
/// 随机目标用 RunState.Rng.CombatTargets（和「灾难」同一条随机源，多人可复现）。
/// </summary>
public class SnowAccumulation : JinModCard
{
    public SnowAccumulation() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ChillMechanics.CreateTip(),
        HoverTipFactory.FromPower<SlipperyPower>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null) return;

        foreach (var enemy in CombatState.Enemies.ToList())
        {
            if (enemy.IsDead) continue;

            await ChillMechanics.GainChill(choiceContext, enemy, 1, Owner.Creature, this);
        }

        // 冰寒可能触发寒潮等伤害打死敌人 → 重新取存活敌人再随机
        List<Creature> alive = CombatState.Enemies.Where(e => !e.IsDead).ToList();
        if (alive.Count == 0) return;

        Creature? target = Owner.RunState.Rng.CombatTargets.NextItem(alive);
        if (target == null) return;

        await PowerCmd.Apply<SlipperyPower>(
            choiceContext,
            target,
            1m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
