using System;
using System.Linq;
using MegaCrit.Sts2.Core.Runs;

namespace JinMod.JinModCode.Visuals;

/// <summary>读 run 状态的小工具（非战斗场景没有 NCreature 可查，只能从 run 里判断角色）。</summary>
public static class JinRunInfo
{
    /// <summary>当前 run 的第一个玩家是不是琴恩。</summary>
    public static bool IsJinRun()
    {
        try
        {
            RunState? state = RunManager.Instance.DebugOnlyGetState();
            return state?.Players.FirstOrDefault()?.Character is Character.JinMod;
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 读取 run 角色失败（已忽略）：{e.Message}");
            return false;
        }
    }
}
