using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 瞬间防御。0 费技能，罕见，保留。
/// 获得 3(6) 点格挡。如果你的格挡值等于怪物意图伤害之和，获得 25 热气值并抽 1 张牌。
/// 升级：3 → 6。
///
/// 「意图伤害之和」= 所有存活敌人的攻击意图的显示总伤害（含多段 × 次数，
/// 走 AttackIntent.GetTotalDamage，和意图图标上的数字同一套算法）。
/// </summary>
public class InstantGuard : JinModCard
{
    private const int HeatGain = 25;

    public InstantGuard() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block), HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(3m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        int incoming = TotalAttackIntentDamage();
        if (Owner.Creature.Block != incoming) return;

        await HeatMechanics.GainHeat(choiceContext, Owner.Creature, HeatGain, this);
        await CardPileCmd.Draw(choiceContext, 1m, Owner);
    }

    /// <summary>所有存活敌人攻击意图的显示总伤害之和。</summary>
    private int TotalAttackIntentDamage()
    {
        if (CombatState == null) return 0;

        var targets = CombatState.Players.Select(p => p.Creature);
        int total = 0;
        foreach (var enemy in CombatState.Enemies)
        {
            if (enemy.IsDead) continue;

            var intents = enemy.Monster?.NextMove?.Intents;
            if (intents == null) continue;

            foreach (var intent in intents)
            {
                if (intent is AttackIntent attack)
                {
                    total += attack.GetTotalDamage(targets, enemy);
                }
            }
        }

        return total;
    }

    protected override void OnUpgrade()
    {
        // 3 → 6
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}
