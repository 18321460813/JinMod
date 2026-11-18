using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 运行时造牌的小工具：把指定卡加入手牌（可选直接给升级版）。
///
/// 用法：<c>await JinCards.AddToHand&lt;IceBlossom&gt;(ctx, Owner, upgraded: true);</c>
/// </summary>
public static class JinCards
{
    public static async Task AddToHand<TCard>(
        PlayerChoiceContext choiceContext,
        Player player,
        bool upgraded = false) where TCard : CardModel
    {
        if (player.Creature?.CombatState is not { } combat) return;

        TCard card = combat.CreateCard<TCard>(player);

        if (upgraded)
        {
            card.UpgradeInternal();
            card.FinalizeUpgradeInternal();
        }

        await CardPileCmd.Add(card, PileType.Hand);
    }
}
