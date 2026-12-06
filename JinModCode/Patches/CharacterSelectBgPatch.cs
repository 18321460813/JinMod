using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.Blitz;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.Dread;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 角色选择界面的自定义背景（普通选人 / 恐惧模式 / 极速模式 三个界面共用一套注入逻辑）。
///
/// 背景场景（.tscn）无法用 PckPacker 打包，所以改成运行时代码注入：
/// 钩住各界面自己的 SelectCharacter，在原生背景之上叠一张自己的图。
/// 切到其它角色时，原生代码会清空 AnimatedBg 的所有子节点，我们的节点会被一起清掉。
///
/// 三个界面的容器位置不一样（普通: AnimatedBg / 恐惧: %AnimatedBg / 极速: AnimatedBg），
/// 而且 AnimatedBg 是给原版 Spine 背景用的放大画布（2560x1200 再放大 1.1 倍），
/// 所以不能直接 FullRect —— 要把「屏幕矩形」逆变换回父节点局部坐标再铺。
/// </summary>
internal static class CharacterSelectBgInjector
{
    private const string BgPath = "res://JinMod/images/ui/char_select_bg_jinmod.png";
    private const string NodeName = "JinModSelectBg";

    public static void Inject(Control screen, CharacterModel? character)
    {
        if (character is not Character.JinMod) return;

        Control? container = screen.GetNodeOrNull<Control>("%AnimatedBg")
                             ?? screen.GetNodeOrNull<Control>("AnimatedBg");
        if (container == null)
        {
            MainFile.Logger.Warn("[JinMod] 选人背景：找不到 AnimatedBg 容器");
            return;
        }

        // 先清掉可能存在的旧节点，避免重复叠加
        foreach (Node child in container.GetChildren())
        {
            if (child.Name == NodeName)
            {
                container.RemoveChildSafely(child);
                child.QueueFreeSafely();
            }
        }

        Texture2D? tex = ResourceLoader.Load<Texture2D>(BgPath);
        if (tex == null)
        {
            MainFile.Logger.Warn($"[JinMod] 选人背景图加载失败: {BgPath}");
            return;
        }

        var rect = new TextureRect
        {
            Name = NodeName,
            Texture = tex,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };

        // 把屏幕区域换算回父节点局部坐标，让图正好铺满屏幕
        Transform2D inv = container.GetGlobalTransform().AffineInverse();
        Vector2 viewportSize = screen.GetViewportRect().Size;
        Vector2 topLeft = inv * Vector2.Zero;
        Vector2 bottomRight = inv * viewportSize;

        rect.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        rect.Position = topLeft;
        rect.Size = bottomRight - topLeft;
        rect.Scale = Vector2.One;

        container.AddChildSafely(rect);

        MainFile.Logger.Info($"[JinMod] 已应用自定义选人背景（{screen.GetType().Name}）");
    }
}

/// <summary>普通选人界面。</summary>
[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))]
public static class CharacterSelectBgPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCharacterSelectScreen __instance, NCharacterSelectButton charSelectButton)
    {
        CharacterSelectBgInjector.Inject(__instance, charSelectButton?.Character);
    }
}

/// <summary>恐惧模式（Dread）的选人界面。</summary>
[HarmonyPatch(typeof(NDreadScreen), nameof(NDreadScreen.SelectCharacter))]
public static class DreadSelectBgPatch
{
    [HarmonyPostfix]
    public static void Postfix(NDreadScreen __instance, NCharacterSelectButton charSelectButton)
    {
        CharacterSelectBgInjector.Inject(__instance, charSelectButton?.Character);
    }
}

/// <summary>极速模式（Blitz）的选人界面。</summary>
[HarmonyPatch(typeof(NBlitzScreen), nameof(NBlitzScreen.SelectCharacter))]
public static class BlitzSelectBgPatch
{
    [HarmonyPostfix]
    public static void Postfix(NBlitzScreen __instance, NCharacterSelectButton charSelectButton)
    {
        CharacterSelectBgInjector.Inject(__instance, charSelectButton?.Character);
    }
}
