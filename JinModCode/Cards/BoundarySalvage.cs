using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 境界打捞。1 费技能，稀有，消耗。
/// 选择至多 1(2) 张已消耗的牌，将其放入你的手牌。
///
/// 参考原版「涅奥之怒」(NEOWS_FURY)：同样是「造成伤害 + 把至多 N 张牌从弃牌堆拿回手牌」里的
/// 「拿牌」那半段，只是把弃牌堆换成消耗牌堆，并去掉伤害、加上消耗。
/// 选择界面用 CardSelectCmd.FromCombatPile（原版那套多选格），min 0 / max = Cards，
/// 可取消 —— 对应卡面的「至多」。
/// </summary>
public class BoundarySalvage : JinModCard
{
    public BoundarySalvage() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var exhaustPile = PileType.Exhaust.GetPile(Owner);
        if (exhaustPile == null || exhaustPile.Cards.Count == 0) return;

        int maxPick = (int)DynamicVars["Cards"].BaseValue;
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, maxPick) { Cancelable = true };

        List<CardModel> picked = (await CardSelectCmd.FromCombatPile(
            choiceContext, exhaustPile, Owner, prefs)).ToList();

        if (picked.Count == 0) return;

        foreach (CardModel card in picked)
        {
            await CardPileCmd.Add(card, PileType.Hand);
        }

        MainFile.Logger.Info($"[JinMod] 境界打捞：从消耗牌堆取回 {picked.Count} 张");
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
