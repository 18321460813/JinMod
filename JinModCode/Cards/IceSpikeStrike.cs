using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冰锥打击。3 费攻击，罕见。
/// 造成 28(36) 点伤害。如果这张牌击杀了敌人，则添加 3 张冰花到你的手牌。
///
/// 击杀判定参考原版「分离」（Sunder）：只看这张牌自己的伤害结果里有没有 WasTargetKilled。
/// 名字里含「打击」，并且带 Strike 标签（吃原版「打击木偶」的加成）；
/// 但稀有度不是 Basic，所以原版「涡旋」附魔（只附 Basic 的打击/防御）附不到它身上。
/// </summary>
public class IceSpikeStrike : JinModCard
{
    private const int BlossomsOnKill = 3;

    public IceSpikeStrike() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    /// <summary>名字里有「打击」，按原版规则要吃打击木偶（它看的是 CardTag.Strike）。</summary>
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<IceBlossom>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(28m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        var results = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        bool killed = results.Results
            .SelectMany(r => r)
            .Any(r => r.WasTargetKilled);

        if (!killed) return;

        for (int i = 0; i < BlossomsOnKill; i++)
        {
            await JinCards.AddToHand<IceBlossom>(choiceContext, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(8m);
    }
}
