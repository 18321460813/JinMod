using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 冰封：在你的回合开始时，给予所有敌人 1 层冰寒。
/// </summary>
public class IceSealPower : JinModPower
{
    public override MegaCrit.Sts2.Core.Entities.Powers.PowerType Type => MegaCrit.Sts2.Core.Entities.Powers.PowerType.Buff;

    public override MegaCrit.Sts2.Core.Entities.Powers.PowerStackType StackType => MegaCrit.Sts2.Core.Entities.Powers.PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        if (Owner.CombatState == null) return;

        var enemies = Owner.CombatState.Enemies.Where(e => !e.IsDead).ToList();
        if (enemies.Count == 0) return;

        Flash();
        foreach (var enemy in enemies)
        {
            await ChillMechanics.GainChill(choiceContext, enemy, 1, Owner, null);
        }
    }
}
