using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Console;

/// <summary>
/// 调试指令：直接播放琴恩的某个战斗动作，方便调对齐和看效果。
///
///   jinanim list          列出所有动作
///   jinanim idle          播放待机
///   jinanim glove         整理手套
///   jinanim guard         站姿防御
///   jinanim crouch        蹲姿防御
///   jinanim hit           受击
///   jinanim ice_fang_blade  卡牌「冻牙冰刃」的专属动作
///   jinanim ice_fang_blade_od  冻牙冰刃触发超载时的动作（普通版前 25 帧 + 超载 27 帧）
///   jinanim void_snowstorm     虚空刃雪风·未触发当身的 8 帧
///   jinanim void_snowstorm_dash  虚空刃雪风·冲刺段（单播帧，不带跑位）
///   jinanim void_od_stance / void_od_draw1 / void_od_flash / void_od_draw2 / void_od_end
///                          虚空刃雪风·超载（五闪）的五个分段（单播帧）
///   jinanim vs            虚空刃雪风·当身整段演出（架势 → 怪物出手 → 冲到敌人身后 → 收招 → 瞬移回原位）
///   jinanim vsod          虚空刃雪风·超载五闪整段演出（架势 → 五轮拔刀/穿身 → 收刀定格 → 回原位）
///   jinanim pn            炼狱冰夜整段演出（起手 → 吊在剑上随机抖动 3 秒 → 收尾）
///   jinanim pn            炼狱冰夜整段演出（起手 → 吊在剑上随机抖动 3 秒 → 收尾）
///   jinanim on / off      显示/隐藏自定义立绘（对比原版占位）
/// </summary>
public class JinAnimConsoleCmd : AbstractConsoleCmd
{
    private static readonly string[] Actions =
    [
        "idle", "glove", "guard", "crouch", "hit", "victory", "overload", "attack", "death",
        "ice_fang_blade", "ice_fang_blade_od",
        "void_snowstorm", "void_snowstorm_parry", "void_snowstorm_dash", "void_snowstorm_end",
        "void_od_stance", "void_od_draw1", "void_od_flash", "void_od_draw2", "void_od_end",
        "ice_wing",
        "purgatory_night", "purgatory_night_end",
    ];

    public override string CmdName => "jinanim";

    public override string Args => "<动作名|list|on|off>";

    public override string Description => "JinMod: 播放琴恩的战斗动作（调试用）。";

    public override bool IsNetworked => false;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null)
        {
            return new CmdResult(false, "当前没有琴恩的立绘实例（需要在一场战斗中，且角色是如月琴恩）。");
        }

        if (args.Length == 0)
        {
            return new CmdResult(false, $"用法：jinanim <{string.Join("|", Actions)}|list|on|off>");
        }

        string action = args[0].Trim().ToLowerInvariant();

        switch (action)
        {
            case "list":
                return new CmdResult(true, "可用动作：" + string.Join(" / ", body.AvailableAnimations));

            case "on":
                body.Visible = true;
                return new CmdResult(true, "已显示自定义立绘。");

            case "off":
                body.Visible = false;
                return new CmdResult(true, "已隐藏自定义立绘（可看到原本的占位身体）。");

            case "vs":
                // 整段当身演出，不用凑齐「当身」条件也能看
                _ = JinCinematics.PlayVoidSnowstormStanceAsync(body.Entity!, body.Entity?.CombatState);
                return new CmdResult(true, "播放：虚空刃雪风·当身整段演出");

            case "vsod":
                // 整段超载五闪演出（伤害不会结算，只是看动作）
                _ = JinCinematics.PlayVoidSnowstormOdAsync(body.Entity!, body.Entity?.CombatState);
                return new CmdResult(true, "播放：虚空刃雪风·超载五闪整段演出");

            case "pn":
                // 炼狱冰夜整段演出：起手 → 吊在剑上抖动 → 收尾（不结算效果）
                _ = JinCinematics.PlayPurgatoryNightAsync(body.Entity!, body.Entity?.CombatState);
                return new CmdResult(true, "播放：炼狱冰夜整段演出");

            default:
                if (!Actions.Contains(action))
                {
                    return new CmdResult(false, $"未知动作：{action}（可用：{string.Join(" / ", Actions)}）");
                }
                body.PlayDebug(action);
                return new CmdResult(true, $"播放动作：{action}");
        }
    }
}
