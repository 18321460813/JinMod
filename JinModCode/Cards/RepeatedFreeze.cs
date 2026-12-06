using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 暴风雪（原名「重复冻结」，类名/ID 保持不变以免破坏存档）。X 费技能，稀有，消耗。
/// 将 X（升级后 X+1）张冰花加入你的手牌。
///
/// X 的取值用 CardModel.ResolveEnergyXValue()（会吃到奇美拉之类的 X 修正）。
/// 加进来的是**未升级**的冰花（设计稿写的是「冰花」，不是「冰花+」）。
/// </summary>
public class RepeatedFreeze : JinModCard
{
    public RepeatedFreeze() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override bool HasEnergyCostX => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int count = ResolveEnergyXValue() + (IsUpgraded ? 1 : 0);
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            await JinCards.AddToHand<IceBlossom>(choiceContext, Owner);
        }

        MainFile.Logger.Info($"[JinMod] 暴风雪：加入 {count} 张冰花");
    }

    protected override void OnUpgrade()
    {
        // 升级效果就是「+1 张」，写在 OnPlay 里，这里不需要改数值
    }
}
