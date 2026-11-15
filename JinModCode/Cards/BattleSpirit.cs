using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 战意。1 费技能，普通。
/// 抽 2 张牌，在本回合获得 3(5) 点力量（回合结束自动失去）。
///
/// 临时力量用游戏自带的 TemporaryStrengthPower 派生类实现（参照铁甲战士的「预备打击」）：
/// 施加 BattleSpiritPower 会同时给等量 StrengthPower，并在回合结束时按层数扣回去。
/// </summary>
public class BattleSpirit : JinModCard
{
    public BattleSpirit() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2),
        new PowerVar<StrengthPower>(3m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 先抽牌，再获得力量
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

        await PowerCmd.Apply<BattleSpiritPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars.Strength.BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 3 → 5
        DynamicVars.Strength.UpgradeValueBy(2m);
    }
}
