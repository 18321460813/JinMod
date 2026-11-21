using Godot;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Console;

/// <summary>
/// 调试指令：炼狱冰夜逐帧横向微调（画布像素），改完立刻能看到。
///
///   jinx                  打印当前所有非 0 的逐帧偏移
///   jinx 13 -46           把第 13 帧往左挪 46 像素（正数向右）
///   jinxe 6 40            同上，但改的是收尾段 purgatory_night_end
///   jinx clear            清空（两段都清）
///
/// 调好之后把 jinx 打印出来的数值发我，我写进生成脚本的 xoffset 表里固化。
/// </summary>
public class JinFrameXConsoleCmd : AbstractConsoleCmd
{
    private const string StartAnim = "purgatory_night";
    private const string EndAnim = "purgatory_night_end";

    public override string CmdName => "jinx";

    public override string Args => "[<帧号> <像素> | e <帧号> <像素> | clear]";

    public override string Description => "JinMod: 炼狱冰夜逐帧横向微调（画布像素，正数向右）。";

    public override bool IsNetworked => false;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null || !GodotObject.IsInstanceValid(body))
        {
            return new CmdResult(false, "当前没有琴恩的立绘实例（要在一场战斗中）。");
        }

        if (args.Length == 0)
        {
            return new CmdResult(true,
                $"{StartAnim}: {body.DescribeFrameOffsets(StartAnim)}\n" +
                $"{EndAnim}: {body.DescribeFrameOffsets(EndAnim)}");
        }

        string first = args[0].Trim().ToLowerInvariant();

        if (first == "clear")
        {
            for (int i = 0; i < 64; i++)
            {
                body.NudgeFrameX(StartAnim, i, 0f);
                body.NudgeFrameX(EndAnim, i, 0f);
            }
            return new CmdResult(true, "已清空（注意：只是运行时清零，重启后恢复成配置里的值）。");
        }

        string anim = StartAnim;
        int offset = 0;
        if (first == "e" || first == "end")
        {
            anim = EndAnim;
            offset = 1;
        }

        if (args.Length < offset + 2
            || !int.TryParse(args[offset], out int frame)
            || !float.TryParse(args[offset + 1], out float dx))
        {
            return new CmdResult(false, "用法：jinx <帧号> <像素>  或  jinxe <帧号> <像素>  或  jinx clear");
        }

        if (!body.NudgeFrameX(anim, frame, dx))
        {
            return new CmdResult(false, $"帧号 {frame} 超出范围，或者没有这个动作。");
        }

        return new CmdResult(true, $"{anim} 第 {frame} 帧 {(dx >= 0 ? "右移" : "左移")} {MathF.Abs(dx)} 像素。" +
                                    $" 当前：{body.DescribeFrameOffsets(anim)}");
    }
}
