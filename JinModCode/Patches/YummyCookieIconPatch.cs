using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using JinMod.JinModCode.Extensions;
using JinChar = JinMod.JinModCode.Character.JinMod;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 美味饼干（YUMMY_COOKIE）：原版按角色换图（yummy_cookie_ironclad / _silent / …），
/// 琴恩不是原版角色，会落回铁甲战士那张。这里在琴恩持有它时换成我们自己的图。
///
/// 覆盖三处：HUD 小图标、hover 描边、遗物详情大图。
/// </summary>
[HarmonyPatch(typeof(RelicModel))]
public static class YummyCookieIconPatch
{
    private const string CookieId = "YUMMY_COOKIE";

    private static bool IsJinCookie(RelicModel? model)
    {
        try
        {
            return model != null
                   && model.Id.Entry.Equals(CookieId, StringComparison.OrdinalIgnoreCase)
                   && model.Owner?.Character is JinChar;
        }
        catch
        {
            return false;
        }
    }

    [HarmonyPatch(nameof(RelicModel.PackedIconPath), MethodType.Getter)]
    [HarmonyPostfix]
    public static void PackedIconPostfix(RelicModel __instance, ref string __result)
    {
        if (IsJinCookie(__instance)) __result = "yummy_cookie_jin.png".RelicImagePath();
    }

    [HarmonyPatch("get_PackedIconOutlinePath")]
    [HarmonyPostfix]
    public static void OutlinePostfix(RelicModel __instance, ref string __result)
    {
        if (IsJinCookie(__instance)) __result = "yummy_cookie_jin_outline.png".RelicImagePath();
    }

    [HarmonyPatch("get_BigIconPath")]
    [HarmonyPostfix]
    public static void BigIconPostfix(RelicModel __instance, ref string __result)
    {
        if (IsJinCookie(__instance)) __result = "yummy_cookie_jin.png".BigRelicImagePath();
    }
}
