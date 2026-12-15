using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using JinMod.JinModCode.Visuals;

namespace JinMod.JinModCode.Patches;

/// <summary>
/// 给每个敌方立绘挂一个「冻结染色」驱动器（JinModCode/Visuals/FreezeTintDriver）。
///
/// 驱动器自己每帧读 FreezePower 层数：>0 变冷白偏蓝、=0 还原，
/// 所以不需要监听能力增减事件，也不会有「事件漏发」导致颜色卡住的问题。
/// 玩家角色（琴恩）不处理——它自己有单独的立绘逻辑。
/// </summary>
[HarmonyPatch(typeof(NCreatureVisuals), nameof(NCreatureVisuals._Ready))]
public static class FreezeTintPatch
{
    private const string DriverName = "JinFreezeTint";

    [HarmonyPostfix]
    public static void Postfix(NCreatureVisuals __instance)
    {
        try
        {
            NCreature? node = null;
            for (Node? n = __instance.GetParent(); n != null; n = n.GetParent())
            {
                if (n is NCreature c)
                {
                    node = c;
                    break;
                }
            }

            if (node?.Entity == null) return;
            if (node.Entity.Player != null) return;          // 只处理敌人

            if (__instance.GetNodeOrNull<FreezeTintDriver>(DriverName) != null) return;

            var driver = new FreezeTintDriver
            {
                Name = DriverName,
                Creature = node.Entity,
                Visuals = __instance,
            };

            __instance.AddChild(driver);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 冻结染色挂载失败（已忽略）：{e.Message}");
        }
    }
}
