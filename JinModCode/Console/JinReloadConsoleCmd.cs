using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Console;

/// <summary>
/// 调试指令：热重载 visuals.json —— 改完参数不用重开战斗、更不用重新编译。
///
///   jinreload
///
/// 注意：只影响「读文件时按需取值」的参数（大小、位移、残影、纹章、语音、动作速度等）。
/// 动作帧的数量/贴图是立绘创建时生成的，改那些还是得重开一场战斗。
/// 要改的是 mods\JinMod\visuals.json（部署副本），满意后再回填仓库根目录那份。
/// </summary>
public class JinReloadConsoleCmd : AbstractConsoleCmd
{
    public override string CmdName => "jinreload";

    public override string Args => "";

    public override string Description => "JinMod: 热重载 visuals.json（改完视觉参数不用重开战斗）。";

    public override bool IsNetworked => false;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null)
        {
            return new CmdResult(false, "当前没有琴恩的立绘实例（需要在一场战斗中，且角色是如月琴恩）。");
        }

        body.ReloadSettings();
        return new CmdResult(true, "已重新读取 visuals.json 并应用（残影池已重建、位置已重算）。");
    }
}
