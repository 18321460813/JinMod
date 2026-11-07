using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 裂冰。0 费攻击，罕见。造成 4(7) 点伤害。
/// 你每给予冰寒，就将这张牌从弃牌堆放回手牌（由 ChillMechanics 统一触发）。
/// </summary>
public class ShatterIce : JinModCard
{
    public ShatterIce() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }

    /// <summary>把弃牌堆里所有的「裂冰」放回手牌。由 ChillMechanics.GainChill 调用。</summary>
    public static async Task ReturnFromDiscard(PlayerChoiceContext choiceContext, Player player)
    {
        var discard = PileType.Discard.GetPile(player);
        if (discard == null) return;

        foreach (var card in discard.Cards.OfType<ShatterIce>().ToList())
        {
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }
}
