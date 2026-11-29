using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 二择。1(0) 费技能，罕见。
/// 抽 2 张牌，选择其中一张将其打出并消耗。
/// 升级：费用 1 → 0。
/// 只抽到 1 张时直接打出那一张（不弹选择框）；一张都抽不到则什么也不发生。
/// </summary>
public class Mixup : JinModCard
{
    private const int DrawCount = 2;

    public Mixup() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override void OnUpgrade()
    {
        // 升级只降费（1 → 0）
        EnergyCost.UpgradeBy(-1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var drawn = (await CardPileCmd.Draw(choiceContext, DrawCount, Owner)).ToList();

        // 无法抽牌 → 无事发生
        if (drawn.Count == 0) return;

        // 只抽到一张 → 直接用它，不弹选择框
        CardModel chosen = drawn[0];

        if (drawn.Count > 1)
        {
            var picked = await CardSelectCmd.FromChooseACardScreen(choiceContext, drawn, Owner, canSkip: false);
            if (picked != null) chosen = picked;
        }

        // 打出并消耗
        chosen.ExhaustOnNextPlay = true;
        await CardCmd.AutoPlay(choiceContext, chosen, null);
    }
}
