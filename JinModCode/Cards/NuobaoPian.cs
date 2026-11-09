using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 诺宝片。0 费技能，稀有，消耗。
/// 获得 1 点能量，获得 25 热气值，抽 1 张牌。
/// 升级：获得固有。
/// </summary>
public class NuobaoPian : JinModCard
{
    private const int HeatGain = 25;

    public NuobaoPian() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获得 1 点能量
        await PlayerCmd.GainEnergy(1m, Owner);

        // 获得 25 热气值（受上限 100 限制）
        await HeatMechanics.GainHeat(choiceContext, Owner.Creature, HeatGain, this);

        // 抽 1 张牌
        await CardPileCmd.Draw(choiceContext, 1m, Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
