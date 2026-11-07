using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace JinMod.JinModCode;

//You're recommended but not required to keep all your code in this package and all your assets in the JinMod folder.
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "JinMod"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();

        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);
     
        Harmony harmony = new(ModId);

        harmony.PatchAll(assembly);

        // 启动后打印一次卡池组成，方便排查“商店/奖励拿不到卡”这类问题。
        // 延迟是为了避免过早触发 CardPoolModel.AllCards 的惰性缓存。
        Task.Run(async () =>
        {
            await Task.Delay(10000);
            try
            {
                var pool = MegaCrit.Sts2.Core.Models.ModelDb.CardPool<JinMod.JinModCode.Character.JinModCardPool>();
                var cards = pool.AllCards.ToList();
                Logger.Warn($"[JinMod] pool={cards.Count} -> {string.Join(", ", cards.Select(c => $"{c.Id}({c.Type}/{c.Rarity})"))}");
            }
            catch (Exception e)
            {
                Logger.Warn($"[JinMod] pool dump failed: {e}");
            }
        });
    }
}
