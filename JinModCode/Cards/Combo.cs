using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 连段。1(0) 费技能，罕见。
/// 你的手牌中每有一张有保留词条的牌，就获得 1 点能量。升级：费用 1 → 0。
///
/// 数的是「手牌里带 Retain 关键词的牌」（含这张牌自己打出去之前的手牌状态），
/// 不会把刚打出的这张牌算进去（它已经离开手牌）。
/// </summary>
public class Combo : JinModCard
{
    public Combo() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Retain), HoverTipFactory.ForEnergy(this)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hand = PileType.Hand.GetPile(Owner);
        if (hand == null) return;

        int count = hand.Cards.Count(c => c.Keywords.Contains(CardKeyword.Retain));
        if (count <= 0) return;

        await PlayerCmd.GainEnergy(count, Owner);
        MainFile.Logger.Info($"[JinMod] 连段：手牌中有 {count} 张保留牌，获得 {count} 点能量");
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
