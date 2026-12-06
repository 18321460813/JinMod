using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Multiplayer;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 首次进入主菜单时弹一次「致玩家」。
///
/// 判定方式：user:// 下的标记文件（Godot 的用户目录，实际是 %APPDATA%\SlayTheSpire2\ 那套）。
///   文件不存在 → 弹窗 → 玩家点「知道了」→ 写标记 → 以后不再弹。
/// 按机器算，不按存档算：重装/清 AppData 会再弹一次，这是预期行为。
///
/// 弹窗用游戏自己的 NGenericPopup（和「退出并加入队伍」确认框同一套），
/// 自动继承游戏的字体/描边/按钮样式，不用自己搭 UI。
/// </summary>
[HarmonyPatch(typeof(NMainMenu), nameof(NMainMenu._Ready))]
public static class JinWelcomePopupPatch
{
    private const string FlagPath = "user://jinmod_welcome_shown.flag";
    private const string Table = "jinmod_misc";

    /// <summary>
    /// 整体缩放：原版弹窗的正文是「字号自适应」的（MegaLabel 会二分查找出
    /// 刚好塞满控件的大小），所以直接改字号没用 —— 它会自己缩回去。
    /// 要「字更大」只能把整个弹窗放大：1.0 = 原样，1.3 = 大约大两号。
    /// </summary>
    private const float PopupScale = 1.3f;

    [HarmonyPostfix]
    public static void Postfix()
    {
        try
        {
            if (Godot.FileAccess.FileExists(FlagPath)) return;
            _ = ShowAsync();
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 首启弹窗触发失败：{e.Message}");
        }
    }

    private static async Task ShowAsync()
    {
        try
        {
            if (NModalContainer.Instance == null)
            {
                MainFile.Logger.Warn("[JinMod] 首启弹窗跳过：NModalContainer 还没准备好（下次启动再试）");
                return;
            }

            NGenericPopup? popup = NGenericPopup.Create();
            if (popup == null) return;

            NModalContainer.Instance.Add(popup);

            var header = new LocString(Table, "JINMOD_WELCOME.header");
            var body = new LocString(Table, "JINMOD_WELCOME.body");
            var confirm = new LocString(Table, "JINMOD_WELCOME.confirm");

            // 先把正文取出来，长度能证明本地化表确实加载到了（而不是空文本）
            string raw = body.GetRawText();
            MainFile.Logger.Info($"[JinMod] 首启弹窗已弹出（正文 {raw.Length} 字，等玩家点确认）");

            // WaitForConfirmation 是同步把文本塞进弹窗后返回 Task，
            // 所以要先调用它，再改排版，否则我们的设置会被它覆盖。
            Task<bool> confirmation = popup.WaitForConfirmation(body, header, null, confirm);
            StyleBody(popup);

            await confirmation;

            WriteFlag();
            MainFile.Logger.Info($"[JinMod] 首启弹窗已显示并关闭（正文 {raw.Length} 字）");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 首启弹窗显示失败：{e}");
        }
    }

    /// <summary>
    /// 只做两件事：正文左对齐、整个弹窗按 PopupScale 缩放。
    /// 字号不直接设 —— 那个控件是自适应的，设了也会被它自己算回去。
    /// </summary>
    private static void StyleBody(NGenericPopup popup)
    {
        try
        {
            RichTextLabel? desc = popup.GetNodeOrNull<RichTextLabel>("VerticalPopup/Description");
            if (desc == null)
            {
                MainFile.Logger.Warn("[JinMod] 首启弹窗：找不到正文节点，排版保持原样");
            }
            else
            {
                desc.HorizontalAlignment = HorizontalAlignment.Left;
            }

            ApplyScale(popup);

            // 布局完成（Size 变化）后重新把轴心放到中心，缩放才不会跑偏
            popup.Resized += () => ApplyScale(popup);

            MainFile.Logger.Info(
                $"[JinMod] 首启弹窗排版：左对齐 + 缩放 {PopupScale:0.##}（弹窗 {popup.Size.X:0}x{popup.Size.Y:0}）");
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 首启弹窗排版调整失败（不影响弹窗本身）：{e.Message}");
        }
    }

    private static void ApplyScale(Control popup)
    {
        popup.PivotOffset = popup.Size / 2f;
        popup.Scale = Vector2.One * PopupScale;
    }

    private static void WriteFlag()
    {
        try
        {
            Godot.FileAccess? f = Godot.FileAccess.Open(FlagPath, Godot.FileAccess.ModeFlags.Write);
            if (f == null)
            {
                MainFile.Logger.Warn($"[JinMod] 首启标记打不开：{Godot.FileAccess.GetOpenError()}");
                return;
            }
            f.StoreLine("shown");
            f.Close();
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 首启标记写入失败：{e.Message}");
        }
    }
}
