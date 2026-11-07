using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace JinMod.JinModCode.Mechanics;

/// <summary>
/// 冻结：使敌人跳过它的下一回合。
/// 若该敌人本来就会因其它原因被击晕，冻结不会被消耗（保留到之后生效）。
/// </summary>
public static class FreezeMechanics
{
    /// <summary>
    /// 悬浮时显示的「冻结」关键词说明（对应 localization/&lt;lang&gt;/static_hover_tips.json）。
    /// </summary>
    public static IHoverTip CreateTip()
    {
        return new HoverTip(
            new LocString("static_hover_tips", "JINMOD_FREEZE.title"),
            new LocString("static_hover_tips", "JINMOD_FREEZE.description"));
    }
}
