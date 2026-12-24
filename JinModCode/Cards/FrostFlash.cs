using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰刹翔。1(0) 费技能，普通。
/// （热气值25：选择你手牌中的一张牌，将其变化为「冰花」）
/// 升级：费用 1 → 0。
///
/// 选择+变化的写法参考原版「下去！」(Begone)：CardSelectCmd.FromHand +
/// CombatState.CreateCard + CardCmd.Transform。
/// </summary>
public class FrostFlash : JinModCard
{
    private const int HeatCost = 25;

    public FrostFlash() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HeatMechanics.CreateTip(), HoverTipFactory.FromCard<IceBlossom>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;
        if (CombatState == null) return;

        CardModel? picked = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1),
            context: choiceContext,
            player: Owner,
            filter: null,
            source: this)).FirstOrDefault();

        if (picked == null) return;

        IceBlossom ice = CombatState.CreateCard<IceBlossom>(Owner);
        await CardCmd.Transform(picked, ice);
    }

    protected override void OnUpgrade()
    {
        // 1 → 0
        EnergyCost.UpgradeBy(-1);
    }
}
