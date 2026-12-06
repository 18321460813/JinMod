using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 天照单元。3(2) 费技能，无色 token（不进无色牌奖励、不进百科，逻辑同小刀）。
/// 消耗；进行一个额外回合。
///
/// 额外回合的做法照抄原版药水「龙涎香」(Ambergris)：给自己贴 1 层 ExtraTurnPower，
/// 回合切换时游戏会问 ShouldTakeExtraTurn，贴了就会多打一个回合，用完自动减层。
/// </summary>
public class AmaterasuUnit : JinModCard
{
    public AmaterasuUnit() : base(3, CardType.Skill, CardRarity.Token, TargetType.Self, showInCardLibrary: false)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ExtraTurnPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 3 → 2
        EnergyCost.UpgradeBy(-1);
    }
}
