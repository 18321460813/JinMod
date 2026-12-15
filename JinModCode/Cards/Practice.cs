using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 练习。2(1) 费能力，罕见。
/// 在你的回合结束时，给手牌中的 1 张牌添加保留。升级：费用 2 → 1。
///
/// 回合结束时由 PracticePower 处理：弹手牌选择框（候选排除已有保留的牌），
/// 用 连段学习 同一套 CardSelectCmd.FromHand + CardCmd.ApplyKeyword。
/// </summary>
public class Practice : JinModCard
{
    public Practice() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PracticePower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
