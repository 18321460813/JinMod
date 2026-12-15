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
        // 自定义本地化表（首启弹窗那封信）。必须在 LocManager 加载语言之前注册。
        BaseLib.Utils.CustomLocTableManager.Register("jinmod_misc");

        // 预热「冻结染色」着色器：提前编译，并把编译结果写进日志
        Visuals.FreezeTintDriver.Warmup();

        var assembly = Assembly.GetExecutingAssembly();

        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);
     
        Harmony harmony = new(ModId);

        // 逐个补丁类单独应用，而不是 harmony.PatchAll(assembly)：
        // PatchAll 只要有一个类绑定失败（游戏更新改了方法名/签名/参数名）就会整体中断，
        // 后面的补丁全部不生效。逐个 try/catch 可以把影响限制在坏掉的那一个。
        List<Type> patchTypes = assembly.GetTypes()
            .Where(t => t.GetCustomAttributes(typeof(HarmonyPatch), inherit: true).Any())
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .ToList();

        int ok = 0, failed = 0;
        foreach (Type type in patchTypes)
        {
            try
            {
                harmony.CreateClassProcessor(type).Patch();
                ok++;
            }
            catch (Exception e)
            {
                failed++;
                Logger.Error($"[JinMod] 补丁 {type.Name} 应用失败（其余补丁继续生效）：{e}");
            }
        }

        Logger.Info($"[JinMod] 补丁应用结果：{ok} 个成功，{failed} 个失败");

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
