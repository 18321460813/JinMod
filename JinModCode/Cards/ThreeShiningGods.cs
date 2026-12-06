using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 三辉神。0 费技能，稀有，消耗。
/// 将一张随机的单元牌（天照 / 月读 / 须佐）加入你的手牌。
/// 升级：改为加入**升级过**的单元牌。
///
/// 随机用 CombatCardSelection（和「厄运扳机」抽诅咒同一路），多人/读档都能复现。
/// 单元牌是 token（Rarity.Token），不进无色牌奖励，也不进百科。
/// </summary>
public class ThreeShiningGods : JinModCard
{
    public ThreeShiningGods() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // 悬浮时把三张单元牌都弹出来，方便直接看懂「随机的单元牌」是什么
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<AmaterasuUnit>(),
        HoverTipFactory.FromCard<TsukuyomiUnit>(),
        HoverTipFactory.FromCard<SusanooUnit>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel pick;
        try
        {
            List<CardModel> units =
            [
                ModelDb.Card<AmaterasuUnit>(),
                ModelDb.Card<TsukuyomiUnit>(),
                ModelDb.Card<SusanooUnit>()
            ];

            CardModel? chosen = Owner.RunState.Rng.CombatCardSelection.NextItem(units);
            if (chosen == null) return;
            pick = chosen;
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 三辉神：取单元牌失败：{e.Message}");
            return;
        }

        if (CombatState == null) return;

        CardModel card = CombatState.CreateCard(pick, Owner);

        if (IsUpgraded)
        {
            card.UpgradeInternal();
            card.FinalizeUpgradeInternal();
        }

        CardCmd.PreviewCardPileAdd(
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner));
        await Cmd.Wait(0.3f);

        MainFile.Logger.Info($"[JinMod] 三辉神：加入 {pick.Id.Entry}（升级={IsUpgraded}）");
    }

    protected override void OnUpgrade()
    {
        // 效果差异写在 OnPlay 里：升级后给升级版单元牌
    }
}
