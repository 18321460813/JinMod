using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 快速取消。0 费技能，稀有，消耗。
/// 热气值 50：把一名敌人的冰寒阈值重置回基础值（清空已转化阶段）。
/// 升级：对全体敌人生效。
/// </summary>
public class QuickCancel : JinModCard
{
    private const int HeatCost = 50;

    public QuickCancel() : base(0, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;

        // 升级后：所有敌人
        List<MegaCrit.Sts2.Core.Entities.Creatures.Creature> targets;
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
            var stage = target.GetPower<ChillStagePower>();
            if (stage == null || stage.Amount <= 0) continue;

            await PowerCmd.ModifyAmount(choiceContext, stage, -stage.Amount, Owner.Creature, this, silent: true);

            // 阶段归零后立刻刷新冰寒的「达到 N 层时」文本（防止能力被移除时漏掉回调）
            ChillMechanics.SyncThreshold(target);
        }
    }
}
