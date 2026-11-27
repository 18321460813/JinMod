using System;
using Godot;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using JinMod.JinModCode.Patches;

namespace JinMod.JinModCode.Console;

/// <summary>
/// 调试指令：休息点（火堆）立绘的实时调参，省得每次改 visuals.json 都要重启、更不用编译。
///
///   jinrest                     打印当前参数（槽位、缩放、位置）
///   jinrest on / off            显示 / 隐藏（隐藏可看到原版 Spine）
///   jinrest scale 1.2           改缩放（1.0 = 沿用原 Spine 节点的缩放）
///   jinrest offset 20 -30       相对原始位置平移（画布像素，正 X 向右）
///   jinrest set 1.2 20 -30      一次改缩放 + 平移
///   jinrest slot 2              预览「2 号位」的样子（会自动镜像），用来调多人模式的位置
///   jinrest info                打印 4 个槽位容器的位置与缩放
///
/// 调好后把数值写进 visuals.json → RestSite（全局）或 RestSite.Slots（逐槽位）。
/// </summary>
public class JinRestConsoleCmd : AbstractConsoleCmd
{
    public override string CmdName => "jinrest";

    public override string Args => "[on|off|scale <倍率>|offset <x> <y>|set <倍率> <x> <y>|slot <1-4>|info]";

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
                $"幕 {JinRestSitePatch.CurrentAct ?? "?"}  槽位 {JinRestSitePatch.CurrentSlot}" +
                $"{(JinRestSitePatch.CurrentMirrored ? "（镜像）" : "")}  " +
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
                    sprite.Scale = new Vector2(
                        (JinRestSitePatch.CurrentMirrored ? -1f : 1f) * JinRestSitePatch.BaseScale.X * s,
                        JinRestSitePatch.BaseScale.Y * s);
                    return new CmdResult(true, $"缩放 = {s:0.###}");

                case "offset":
                    if (args.Length < 3
                        || !float.TryParse(args[1], out float ox)
                        || !float.TryParse(args[2], out float oy))
                        return new CmdResult(false, "用法：jinrest offset <x> <y>");
                    ApplyPosition(sprite, ox, oy);
                    return new CmdResult(true, $"位置偏移 = ({ox:0.#}, {oy:0.#})");

                case "set":
                    if (args.Length < 4
                        || !float.TryParse(args[1], out float sc)
                        || !float.TryParse(args[2], out float sx)
                        || !float.TryParse(args[3], out float sy))
                        return new CmdResult(false, "用法：jinrest set <倍率> <x> <y>");
                    sprite.Scale = new Vector2(
                        (JinRestSitePatch.CurrentMirrored ? -1f : 1f) * JinRestSitePatch.BaseScale.X * sc,
                        JinRestSitePatch.BaseScale.Y * sc);
                    ApplyPosition(sprite, sx, sy);
                    return new CmdResult(true, $"缩放 = {sc:0.###}，位置偏移 = ({sx:0.#}, {sy:0.#})");

                case "slot":
                    if (args.Length < 2 || !int.TryParse(args[1], out int slot) || slot < 1 || slot > 4)
                        return new CmdResult(false, "用法：jinrest slot <1-4>（预览该槽位的镜像与位置）");
                    JinRestSitePatch.ApplySlot(slot);
                    return new CmdResult(true,
                        $"已切换到槽位 {slot}{(slot % 2 == 0 ? "（镜像）" : "")}：位置 {Fmt(sprite.Position)} 缩放 {sprite.Scale.X:0.###}");

                case "info":
                    string dump = string.Join(" | ", JinRestSitePatch.DescribeContainers());
                    return new CmdResult(true, string.IsNullOrEmpty(dump) ? "读不到槽位容器。" : dump);

                default:
                    return new CmdResult(false, "用法：jinrest [on|off|scale <倍率>|offset <x> <y>|set <倍率> <x> <y>|slot <1-4>|info]");
            }
        }
        catch (Exception e)
        {
            return new CmdResult(false, $"调整失败：{e.Message}");
        }
    }

    private static void ApplyPosition(Sprite2D sprite, float ox, float oy)
    {
        float x = (JinRestSitePatch.CurrentMirrored ? -JinRestSitePatch.BasePosition.X : JinRestSitePatch.BasePosition.X) + ox;
        sprite.Position = new Vector2(x, JinRestSitePatch.BasePosition.Y + oy);
    }

    private static string Fmt(Vector2 v) => $"({v.X:0.#}, {v.Y:0.#})";
}
