using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Console;

/// <summary>
/// 调试指令：立刻放一道剑气（试水用，方便不靠卡牌就能看效果）。
///
///   jinwave            立刻在琴恩身上放一道剑气
/// </summary>
public class JinWaveConsoleCmd : AbstractConsoleCmd
{
    public override string CmdName => "jinwave";

    public override string Args => "";

    public override string Description => "JinMod: 立刻播放一次剑气特效（调试用）。";

    public override bool IsNetworked => false;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null)
        {
            return new CmdResult(false, "当前没有琴恩的立绘实例（要在战斗中）。");
        }

        SlashWaveSettings cfg = JinVisualSettings.Load().SlashWave;
        if (cfg == null || !cfg.Enabled)
        {
            return new CmdResult(false, "剑气特效已在配置里关闭（visuals.cfg → SlashWave.Enabled = false）。");
        }

        var vfx = JinSlashWaveVfx.Spawn(body, body.GetParent(), cfg);
        return vfx != null
            ? new CmdResult(true, "剑气已生成。")
            : new CmdResult(false, "剑气生成失败，看日志。");
    }
}
