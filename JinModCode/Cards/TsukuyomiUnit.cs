using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 月读单元。3(2) 费技能，无色 token（不进无色牌奖励、不进百科）。
/// 保留，消耗；获得 1 层无实体。
/// </summary>
public class TsukuyomiUnit : JinModCard
{
    public TsukuyomiUnit() : base(3, CardType.Skill, CardRarity.Token, TargetType.Self, showInCardLibrary: false)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<IntangiblePower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        // 3 → 2
        EnergyCost.UpgradeBy(-1);
    }
}
