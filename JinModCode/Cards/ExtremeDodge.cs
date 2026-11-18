using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 极限闪避。1 费技能，罕见。消耗。
/// 当身：给予 1 层缓慢。
/// 升级：当身：给予所有敌人 1 层缓慢。
///
/// 当身不成立时什么也不发生（牌照样打出去并消耗）。
/// </summary>
public class ExtremeDodge : JinModCard
{
    public ExtremeDodge() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [StanceMechanics.CreateTip(), HoverTipFactory.FromPower<SlowPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SlowPower>(1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!StanceMechanics.IsActive(CombatState)) return;

        decimal layers = DynamicVars["SlowPower"].BaseValue;

        // 升级后：给所有敌人
        List<Creature> targets;
        if (IsUpgraded && CombatState != null)
        {
            targets = CombatState.Enemies.Where(e => !e.IsDead).ToList();
        }
        else
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
            targets = [cardPlay.Target];
        }

        foreach (var target in targets)
        {
            await PowerCmd.Apply<SlowPower>(choiceContext, target, layers, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级效果是「单体 → 全体」，数值仍是 1 层
    }
}
