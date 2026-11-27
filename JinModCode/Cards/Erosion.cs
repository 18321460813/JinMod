using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 侵蚀。1 费攻击，普通。
/// 造成 13(16) 点伤害。获得 1 层脆弱。
/// 将你手牌中的一张牌变化为这张牌。
///
/// 「变化成这张牌」参考原版「生长」（Growth）：用 <see cref="CardModel.CreateClone"/> 复制本体，
/// 克隆会继承升级、附魔等特性；候选牌随机挑一张（和生长一样随机，但只挑可变化的牌）。
/// </summary>
public class Erosion : JinModCard
{
    private const int FrailLayers = 1;

    public Erosion() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Exhaust), HoverTipFactory.FromPower<FrailPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(13m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (CombatState == null) return;

        // 1. 伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        // 2. 获得 1 层脆弱
        await PowerCmd.Apply<FrailPower>(
            choiceContext, Owner.Creature, FrailLayers, Owner.Creature, this);

        // 3. 随机把手里一张牌变成这张牌（复制本体，继承升级/附魔）
        PileType handType = PileType.Hand;
        var hand = handType.GetPile(Owner);
        if (hand == null) return;

        var candidates = hand.Cards.Where(c => c.IsTransformable).ToList();
        if (candidates.Count == 0) return;

        candidates.StableShuffle(Owner.RunState.Rng.CombatCardSelection);
        CardModel target = candidates[0];

        await CardCmd.Transform(target, CreateClone());
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);   // 13 → 16
    }
}
