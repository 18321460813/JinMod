using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 立回。1 费技能，罕见。
///
/// 未升级（立回）：获得 8 点格挡，给予 1 层虚弱。打出后**把这张牌升级**。
/// 升级后（立回+）：0 费，给予 1 层易伤并抽 2 张牌。打出后**把这张牌降级**。
///
/// 所以它会一直在「1 费挡+虚弱」和「0 费易伤」之间来回翻面：
/// 打出前是哪一面就结算哪一面，结算完翻到另一面。
/// </summary>
public class Footsies : JinModCard
{
    public Footsies() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8m, ValueProp.Move),
        new PowerVar<WeakPower>(1m),
        new PowerVar<VulnerablePower>(1m),
        new CardsVar(2),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        if (IsUpgraded)
        {
            // 立回+：0 费，给 1 层易伤 + 抽 2 张牌，然后降级回「立回」
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                cardPlay.Target,
                DynamicVars["VulnerablePower"].BaseValue,
                Owner.Creature,
                this);

            await CardPileCmd.Draw(choiceContext, DynamicVars["Cards"].BaseValue, Owner);

            MainFile.Logger.Info("[JinMod] 立回+：易伤+抽牌后降级");
            CardCmd.Downgrade(this);
            return;
        }

        // 立回：8 格挡 + 1 虚弱，然后升级成「立回+」
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["WeakPower"].BaseValue,
            Owner.Creature,
            this);

        MainFile.Logger.Info("[JinMod] 立回：格挡+虚弱后升级");
        CardCmd.Upgrade(this);
    }

    protected override void OnUpgrade()
    {
        // 升级只降费（1 → 0），数值靠 OnPlay 分支切换
        EnergyCost.UpgradeBy(-1);
    }
}
