using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 须佐单元。0 费技能，无色 token（不进无色牌奖励、不进百科）。
/// 消耗；获得 1 点能量，抽 1 张牌，获得 1(2) 点力量。
///
/// 由「须佐形态」每回合开始时生成，或由「三辉神」随机抽取。
/// </summary>
public class SusanooUnit : JinModCard
{
    public SusanooUnit() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self, showInCardLibrary: false)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(1), new PowerVar<StrengthPower>(1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(DynamicVars["Energy"].BaseValue, Owner);
        await CardPileCmd.Draw(choiceContext, 1m, Owner);
        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StrengthPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 力量 1 → 2
        DynamicVars["StrengthPower"].UpgradeValueBy(1m);
    }
}
