using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 连续变换。0 费技能，稀有。
/// 交换你的弃牌堆与抽牌堆（保持各自的内部顺序，不洗牌）。
/// 升级：获得保留。
/// </summary>
public class ContinuityChange : JinModCard
{
    public ContinuityChange() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var draw = PileType.Draw.GetPile(Owner);
        var discard = PileType.Discard.GetPile(Owner);
        if (draw == null || discard == null) return;

        var drawCards = draw.Cards.ToList();
        var discardCards = discard.Cards.ToList();

        // 用官方移牌接口：它会同时更新牌堆归属、战斗状态登记和界面
        // 注意：不要传 skipVisuals，否则界面不会刷新（看起来像没效果）
        if (discardCards.Count > 0)
        {
            await CardPileCmd.Add(discardCards, PileType.Draw, CardPilePosition.Bottom);
        }
        if (drawCards.Count > 0)
        {
            await CardPileCmd.Add(drawCards, PileType.Discard, CardPilePosition.Bottom);
        }

        MainFile.Logger.Info(
            $"[JinMod] 连续变换：抽牌堆 {drawCards.Count} 张 ←→ 弃牌堆 {discardCards.Count} 张" +
            $"（交换后 抽牌堆 {draw.Cards.Count} 张 / 弃牌堆 {discard.Cards.Count} 张）");
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
