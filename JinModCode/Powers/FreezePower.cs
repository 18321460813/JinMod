using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Godot;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// 冻结。在该角色自己的回合开始时，减少 1 层并跳过本回合；
/// 下个回合继续执行本应在这回合执行的意图。
///
/// 「冻结不浪费」：如果这个敌人本回合已经因其它原因被击晕，则这一层不消耗，顺延到下回合。
///
/// 「冻结！」文字：原版 CreatureCmd.Stun 的眩晕特效里写死了 vfx/STUNNED 的文案，
/// 所以这里改为直接调用 StunInternal 并自己造特效，把文字换成 vfx/JINMOD_FREEZE。
/// </summary>
public class FreezePower : JinModPower
{
    private const string VfxTable = "vfx";
    private const string VfxKey = "JINMOD_FREEZE";

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;
        if (Owner.Monster == null) return;   // 只有敌人有 Monster，玩家侧不处理

        // 本回合已经被别的效果击晕了 → 这一层冻结留着下回合用
        if (Owner.IsStunned) return;

        string? intendedMoveId = Owner.Monster.NextMove?.Id;

        await PowerCmd.Decrement(this);

        // 不用 CreatureCmd.Stun（它弹出的文字是「击晕！」），改用它内部的 StunInternal
        Owner.StunInternal(PlayFreezeVfx, intendedMoveId);
    }

    /// <summary>跳过回合时播放的特效：复用原版眩晕特效，但把文字换成「冻结！」。</summary>
    private Task PlayFreezeVfx(IReadOnlyList<Creature> _)
    {
        var vfx = NStunnedVfx.Create(Owner);
        var container = Owner.GetVfxContainer();

        if (vfx != null && container != null)
        {
            Callable.From(() =>
            {
                container.AddChildSafely(vfx);

                // 原版 _Ready 里会先把文字设成「击晕！」，这里紧接着覆盖掉
                var label = vfx.GetNodeOrNull<MegaLabel>("%Label");
                label?.SetTextAutoSize(GetFreezeLabel());
            }).CallDeferred();
        }

        return Task.CompletedTask;
    }

    private static string GetFreezeLabel()
    {
        return LocString.Exists(VfxTable, VfxKey)
            ? new LocString(VfxTable, VfxKey).GetFormattedText()
            : "冻结！";
    }
}
