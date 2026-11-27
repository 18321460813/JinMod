using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Helpers;
using Godot;
using JinMod.JinModCode.Mechanics;
using JinMod.JinModCode.Powers;
using JinMod.JinModCode.Visuals;
using MegaCrit.Sts2.Core.HoverTips;

namespace JinMod.JinModCode.Cards;

/// <summary>
/// 冻牙冰刃。2 费攻击，罕见。
/// 热气值50：对所有敌人造成 16(20) 点伤害，给予所有敌人 2 层冰寒。
/// 超载：额外对一名随机敌人造成 1 点伤害 4 次。
/// </summary>
public class IceFangBlade : JinModCard
{
    private const int HeatCost = 50;
    private const int ChillLayers = 2;
    private const decimal OverloadDamage = 1m;
    private const int OverloadHits = 4;

    public IceFangBlade() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [OverloadMechanics.CreateTip(), ChillMechanics.CreateTip(), FreezeMechanics.CreateTip()];

    // 超载那段的伤害也用变量，卡面才会随力量/易伤变色
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(16m, ValueProp.Move),
        new DamageVar("OverloadDamage", OverloadDamage, ValueProp.Move),
        new DynamicVar("OverloadHits", OverloadHits),
    ];

    private static void PlayIceFangAnim(bool overloaded)
    {
        try { JinAnimatedBody.Active?.PlayIceFangBlade(overloaded); } catch { }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await HeatMechanics.TrySpendHeat(choiceContext, Owner.Creature, HeatCost, this)) return;
        if (CombatState == null) return;

        // 超载版动作要在出招前就判定好：触发超载 = 换一套更长的演出
        bool overloaded = OverloadMechanics.IsOverloaded(Owner.Creature);

        // 记下演出起点：后面每段伤害都按「从这一刻起算的第 N 帧」等待，
        // 否则两次等待会串行累加（0.75s + 1.55s 就跑到第 46 帧去了）
        double animStartAt = Time.GetTicksMsec() / 1000.0;
        PlayIceFangAnim(overloaded);

        // 剑气：演出播到触发帧时冒出来（独立任务，不阻塞结算）
        ScheduleSlashWave(overloaded);

        // 参考虚空刃雪风：伤害（以及怪物的受击反应）等演出播到第 15 帧再结算
        await WaitUntilFrame(overloaded, DamageFrame, animStartAt);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .Execute(choiceContext);

        foreach (var enemy in CombatState.Enemies.Where(e => !e.IsDead).ToList())
        {
            await ChillMechanics.GainChill(choiceContext, enemy, ChillLayers, Owner.Creature, this);
        }

        if (!overloaded) return;

        // 超载那 4 段跟着演出走：等动画播到 jn330_06 那一帧
        // （合成索引 31 = jn430 前 25 帧 + jn330 第 6 帧）
        int overloadHits = (int)DynamicVars["OverloadHits"].BaseValue;
        await WaitUntilFrame(true, OdDamageFrame, animStartAt);

        // 演出型伤害，逐段独立结算（设计上不算多段攻击牌）
        for (int i = 0; i < overloadHits; i++)
        {
            await DamageCmd.Attack(DynamicVars["OverloadDamage"].BaseValue)
                .FromCard(this, cardPlay)
                .TargetingRandomOpponents(CombatState)
                .Execute(choiceContext);
        }
    }

    /// <summary>按演出时间点触发剑气；极速模式直接立刻生成。</summary>
    private void ScheduleSlashWave(bool overloaded)
    {
        try
        {
            JinVisualSettings settings = JinVisualSettings.Load();
            SlashWaveSettings cfg = settings.SlashWave;
            if (cfg == null || !cfg.Enabled) return;

            JinAnimatedBody? body = JinAnimatedBody.Active;
            if (body == null || !GodotObject.IsInstanceValid(body)) return;

            string anim = overloaded ? "ice_fang_blade_od" : "ice_fang_blade";
            float fps = overloaded ? settings.IceFangBladeOdFps : settings.IceFangBladeFps;
            if (fps < 0.1f) fps = 20f;

            float delay = Mathf.Max(0, cfg.TriggerFrame) / fps;

            if (JinCinematics.IsInstantMode())
            {
                SpawnSlashWave(body, cfg);
                return;
            }

            TaskHelper.RunSafely(DelayedSpawn(body, cfg, delay));
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 剑气排程失败（已忽略）：{e.Message}");
        }
    }

    private static async Task DelayedSpawn(JinAnimatedBody body, SlashWaveSettings cfg, float delay)
    {
        if (delay > 0.02f)
        {
            await Cmd.CustomScaledWait(delay, delay, ignoreCombatEnd: true);
        }

        if (body == null || !GodotObject.IsInstanceValid(body)) return;
        SpawnSlashWave(body, cfg);
    }

    private static void SpawnSlashWave(JinAnimatedBody body, SlashWaveSettings cfg)
    {
        Node? parent = body.GetParent();
        if (parent == null) return;

        JinSlashWaveVfx.Spawn(body, parent, cfg);
    }

    /// <summary>第一段伤害结算的帧（0 基；15 = jn430_15，OD 版同序号）。</summary>
    private const int DamageFrame = 15;

    /// <summary>
    /// 等到「从演出开始算起的第 frameIndex 帧（0 基）」那一刻。
    /// 用绝对时间点算剩余量，避免多次等待串行累加。
    /// </summary>
    private static async Task WaitUntilFrame(bool overloaded, int frameIndex, double animStartAt)
    {
        try
        {
            if (JinCinematics.IsInstantMode()) return;

            JinAnimatedBody? body = JinAnimatedBody.Active;
            if (body == null) return;

            string anim = overloaded ? "ice_fang_blade_od" : "ice_fang_blade";
            float target = body.TimeOfFrameEnd(anim, Mathf.Max(0, frameIndex - 1));
            double elapsed = Time.GetTicksMsec() / 1000.0 - animStartAt;
            float remain = target - (float)elapsed;

            if (remain > 0.02f)
            {
                await Cmd.CustomScaledWait(remain, remain, ignoreCombatEnd: true);
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 等待演出第 {frameIndex} 帧失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>算出某个动作播到第 frameIndex 帧（0 基）那一刻的秒数。</summary>
    private static float BodyFrameTime(bool overloaded, int frameIndex)
    {
        try
        {
            JinAnimatedBody? body = JinAnimatedBody.Active;
            if (body == null) return 0f;

            string anim = overloaded ? "ice_fang_blade_od" : "ice_fang_blade";
            // TimeOfFrameEnd(n) = 第 n 帧结束 = 第 n+1 帧开始，所以减 1 才是该帧开始时刻
            return body.TimeOfFrameEnd(anim, Mathf.Max(0, frameIndex - 1));
        }
        catch
        {
            return 0f;
        }
    }

    /// <summary>OD 版 4 段伤害的触发帧（0 基）：jn330_06 → 合成索引 25 + 6 = 31。</summary>
    private const int OdDamageFrame = 31;

    /// <summary>OD 动画里「普通版那 25 帧」播完的时刻（秒），超载专用段从这里开始。</summary>
    private const int OdBaseFrames = 25;

    private static float OverloadSegmentStart()
    {
        try
        {
            JinAnimatedBody? body = JinAnimatedBody.Active;
            if (body == null) return OdBaseFrames / 20f;
            return body.TimeOfFrameEnd("ice_fang_blade_od", OdBaseFrames - 1);
        }
        catch
        {
            return OdBaseFrames / 20f;
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}
