using System;
using Godot;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using JinMod.JinModCode.Patches;

namespace JinMod.JinModCode.Console;

/// <summary>
/// 调试指令：休息点（火堆）立绘的实时调参，省得每次改 visuals.json 都要重启游戏。
///
///   jinrest                  打印当前参数
///   jinrest on / off         显示 / 隐藏（隐藏可看到原版 Spine）
///   jinrest scale 1.2        改缩放（1.0 = 沿用原 Spine 节点的缩放）
///   jinrest offset 20 -30    相对原始位置平移（画布像素）
///   jinrest set 1.2 20 -30   一次改缩放 + 平移
///
/// 这里的调整只对当前这个休息点生效；调好后把数值写进 visuals.json → RestSite。
/// </summary>
public class JinRestConsoleCmd : AbstractConsoleCmd
{
    public override string CmdName => "jinrest";

    public override string Args => "[on|off|scale <倍率>|offset <x> <y>|set <倍率> <x> <y>]";

    public override string Description => "JinMod: 调整休息点（火堆）立绘的缩放与位置。";

    public override bool IsNetworked => false;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        Sprite2D? sprite = JinRestSitePatch.Current;
        if (sprite == null || !GodotObject.IsInstanceValid(sprite))
        {
            return new CmdResult(false, "当前没有替换后的休息点立绘（要在休息点，且角色是如月琴恩）。");
        }

        if (args.Length == 0)
        {
            return new CmdResult(true,
                $"位置 {Fmt(sprite.Position)}  缩放 {sprite.Scale.X:0.###}  " +
                $"（原始 位置 {Fmt(JinRestSitePatch.BasePosition)} 缩放 {JinRestSitePatch.BaseScale.X:0.###}）");
        }

        string cmd = args[0].Trim().ToLowerInvariant();
        try
        {
            switch (cmd)
            {
                case "on":
                    sprite.Visible = true;
                    return new CmdResult(true, "已显示自定义立绘。");

                case "off":
                    sprite.Visible = false;
                    return new CmdResult(true, "已隐藏自定义立绘（能看到原版 Spine）：jinrest on 恢复。");

                case "scale":
                    if (args.Length < 2 || !float.TryParse(args[1], out float s))
                        return new CmdResult(false, "用法：jinrest scale <倍率>（1.0 = 原大小）");
                    sprite.Scale = JinRestSitePatch.BaseScale * s;
                    return new CmdResult(true, $"缩放 = {s:0.###}");

                case "offset":
                    if (args.Length < 3
                        || !float.TryParse(args[1], out float ox)
                        || !float.TryParse(args[2], out float oy))
                        return new CmdResult(false, "用法：jinrest offset <x> <y>");
                    sprite.Position = JinRestSitePatch.BasePosition + new Vector2(ox, oy);
                    return new CmdResult(true, $"位置偏移 = ({ox:0.#}, {oy:0.#})");

                case "set":
                    if (args.Length < 4
                        || !float.TryParse(args[1], out float sc)
                        || !float.TryParse(args[2], out float sx)
                        || !float.TryParse(args[3], out float sy))
                        return new CmdResult(false, "用法：jinrest set <倍率> <x> <y>");
                    sprite.Scale = JinRestSitePatch.BaseScale * sc;
                    sprite.Position = JinRestSitePatch.BasePosition + new Vector2(sx, sy);
                    return new CmdResult(true, $"缩放 = {sc:0.###}，位置偏移 = ({sx:0.#}, {sy:0.#})");

                default:
                    return new CmdResult(false, "用法：jinrest [on|off|scale <倍率>|offset <x> <y>|set <倍率> <x> <y>]");
            }
        }
        catch (Exception e)
        {
            return new CmdResult(false, $"调整失败：{e.Message}");
        }
    }

    private static string Fmt(Vector2 v) => $"({v.X:0.#}, {v.Y:0.#})";
}
