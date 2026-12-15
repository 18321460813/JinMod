using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 练习的能力：在你的回合结束时，给手牌中的 1 张牌添加保留。
///
/// 钩子在 BeforeSideTurnEnd —— 必须在手牌被弃掉**之前**贴上保留，
/// 所以不能用 AfterSideTurnEnd（那时手牌已经进弃牌堆了）。
/// 选择界面用 CardSelectCmd.FromHand，候选排除已经有保留的牌；
/// 叠多张练习时每层各选一张。
/// </summary>
public class PracticePower : JinModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Retain)];

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        if (Owner.Player is not { } player) return;

        int picks = (int)Amount;
        for (int i = 0; i < picks; i++)
        {
            var hand = PileType.Hand.GetPile(player);
            if (hand == null) return;
            if (!hand.Cards.Any(c => !c.Keywords.Contains(CardKeyword.Retain))) return;

            var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
            CardModel? picked = (await CardSelectCmd.FromHand(
                prefs: prefs,
                context: choiceContext,
                player: player,
                filter: c => !c.Keywords.Contains(CardKeyword.Retain),
                source: this)).FirstOrDefault();

            if (picked == null) return;

            CardCmd.ApplyKeyword(picked, CardKeyword.Retain);
            Flash();
        }
    }
}
