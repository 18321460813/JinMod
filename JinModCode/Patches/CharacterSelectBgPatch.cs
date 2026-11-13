using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 角色选择界面的自定义背景。
///
/// 背景场景（.tscn）无法用 PckPacker 打包，所以改成运行时代码注入：
/// 钩住 NCharacterSelectScreen.SelectCharacter，在原生背景之上叠一张自己的图。
/// 切到其它角色时，原生代码会清空 AnimatedBg 的所有子节点，我们的节点会被一起清掉。
/// </summary>
[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))]
public static class CharacterSelectBgPatch
{
    private const string BgPath = "res://JinMod/images/ui/char_select_bg_jinmod.png";
    private const string NodeName = "JinModSelectBg";

    [HarmonyPostfix]
    public static void Postfix(NCharacterSelectScreen __instance, NCharacterSelectButton charSelectButton)
    {
        // 0.113.0 起 SelectCharacter(NCharacterSelectButton) 不再接收 CharacterModel，
        // 角色改成挂在按钮上：charSelectButton.Character。
        // （旧签名是 SelectCharacter(NCharacterSelectButton, CharacterModel)，
        //   Harmony 会因为找不到名为 characterModel 的参数而抛异常，进而拖垮整套补丁。）
        CharacterModel? characterModel = charSelectButton?.Character;
        if (characterModel is not Character.JinMod) return;

        Control? container = __instance.GetNodeOrNull<Control>("AnimatedBg");
        if (container == null) return;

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
        rect.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        container.AddChildSafely(rect);

        MainFile.Logger.Info("[JinMod] 已应用自定义选人背景");
    }
}
