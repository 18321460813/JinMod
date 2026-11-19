using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Cards;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Relics;

/// <summary>
/// 暴风雪（稀有遗物）。每场战斗开始时，将 2 张「冰花」加入你的手牌。
///
/// 注意时机：战斗最开始手牌还没抽，直接加会被起手抽牌冲掉，
/// 所以挂在「本场战斗第一次玩家回合开始」——那时手牌已经抽好了。
/// </summary>
public class Snowstorm : JinModRelic
{
    private const int Blossoms = 2;

    private bool _givenThisCombat;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task BeforeCombatStart()
    {
        _givenThisCombat = false;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (_givenThisCombat) return;
        if (Owner == null || player != Owner) return;

        _givenThisCombat = true;
        Flash();

        for (int i = 0; i < Blossoms; i++)
        {
            await JinCards.AddToHand<IceBlossom>(choiceContext, player);
        }
    }
}
