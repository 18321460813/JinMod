using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using JinMod.JinModCode.Mechanics;

namespace JinMod.JinModCode.Visuals;

/// <summary>
/// 虚空刃雪风 · 触发当身时的整段演出。
///
/// 编排：
///   1. 架势（jn432 00~02）与怪物出手「同时」开始：架势不再单独等待
///   2. 怪物挥完刀，琴恩身上闪一下斩击，再闪一下格挡（当身成立）
///   3. 冲刺段（jn433 00~23）：单向冲到「最右侧敌人的右边」停住（不换边、不翻面）
///   4. 收招段（jn433 24~36）：在敌人身后原地打完
///   5. 收招结束：直接瞬移回出牌前的位置（不播跑回来的动作）
///
/// 整段是 await 的，卡牌结算会等演出结束再往下走（伤害在演出之后才落地）。
/// </summary>
public static class JinCinematics
{
    /// <summary>怪物攻击前的蓄势等待（快进模式, 普通模式）。</summary>
    private const float AttackWindupFast = 0.35f;
    private const float AttackWindupNormal = 0.45f;

    /// <summary>
    /// 立刻开始「怪物出手」的动画（不等待）。
    /// 卡牌在出牌瞬间调用它，架势和怪物挥刀就是同帧开始的；
    /// 返回的任务由后面的演出 await，等怪物挥完再放斩击/格挡特效。
    /// 场上没有攻击意图的敌人时返回 null。
    /// </summary>
    public static Task? BeginMonsterWindup(ICombatState? combatState)
    {
        try
        {
            Creature? attacker = StanceMechanics.FindAttackingEnemy(combatState);
            if (attacker == null || attacker.GetCreatureNode() == null) return null;
            return CreatureCmd.TriggerAnim(attacker, "Attack", AttackWindupNormal);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 怪物出手动画启动失败（已忽略）：{e.Message}");
            return null;
        }
    }

    public static async Task PlayVoidSnowstormStanceAsync(Creature owner, ICombatState? combatState,
        Func<Task>? onStrike = null, bool parryAlreadyPlaying = false, Task? windup = null)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null || !GodotObject.IsInstanceValid(body)) return;

        // 极速模式（FastMode.Instant）下整段跳过，只保留卡牌效果
        if (IsInstantMode())
        {
            MainFile.Logger.Info("[JinMod] 虚空刃雪风：极速模式，跳过当身演出");
            return;
        }

        try
        {
            // ---- 1+2. 架势与怪物出手「同时」开始 ----
            // 出牌瞬间卡牌就已经起手了；这里不再等架势播完，怪物动画和架势一起走。
            // 只有调试指令（没提前起手）才在这里补一次架势。
            if (!parryAlreadyPlaying)
            {
                body.PlayVoidSnowstormParry();
            }

            Creature? attacker = StanceMechanics.FindAttackingEnemy(combatState);
            // 正常流程里 windup 已经在出牌瞬间就开始播了（和架势同帧）；调试指令没传就现在补一次
            Task? attack = windup;
            if (attack == null && attacker != null && attacker.GetCreatureNode() != null)
            {
                attack = CreatureCmd.TriggerAnim(attacker, "Attack", AttackWindupNormal);
            }

            if (attack != null)
            {
                await attack;
                if (!BodyAlive(body)) return;

                // 斩击打在琴恩身上，紧跟着闪一下格挡（当身成立）
                PlayVfxOnBody(owner, "vfx/vfx_attack_slash");
                await Cmd.CustomScaledWait(0.12f, 0.18f);
                PlayVfxOnBody(owner, "vfx/vfx_block");
                await Cmd.CustomScaledWait(0.25f, 0.4f);
            }

            if (!BodyAlive(body)) return;

            // ---- 3. 单向冲刺到最右侧敌人的右边（不换边、不翻面）----
            // 位移的大头压在 jn433_13 → jn433_14 这一下（瞬移感），伤害也在这一刻结算
            float dashSeconds = body.DurationOf("void_snowstorm_dash");
            float enemyX = ComputeRightmostEnemyX(combatState);
            float targetX = body.TargetLocalXFor(enemyX, body.BehindOffset);
            float jumpAt = body.TimeOfFrameEnd("void_snowstorm_dash", body.JumpFrame);
            body.PlayVoidSnowstormDash();
            await body.DashToAsync(targetX, dashSeconds, onStrike, jumpAt, jumpShare: body.JumpShare);
            if (!BodyAlive(body)) return;

            // ---- 4. 在敌人身后原地收招 ----
            float endSeconds = body.DurationOf("void_snowstorm_end");
            body.PlayVoidSnowstormEnd();
            await Cmd.CustomScaledWait(endSeconds * 0.6f, endSeconds);

            // ---- 5. 收完直接瞬移回原位 ----
            if (BodyAlive(body)) body.TeleportHome();
        }
        catch (Exception e)
        {
            // 演出出问题绝不能影响卡牌结算；位置也一定要还原
            MainFile.Logger.Warn($"[JinMod] 虚空刃雪风当身演出异常（已忽略）：{e.Message}");
            TryTeleportHome(body);
        }
    }

    private static bool BodyAlive(JinAnimatedBody body)
        => body != null && GodotObject.IsInstanceValid(body) && body.IsInsideTree();

    /// <summary>
    /// 把特效放在琴恩「身上」（胸口高度），而不是脚底。
    /// 引擎自带的 PlayOnCreature 用的是角色节点原点（脚底），所以会跑到人物下方。
    /// </summary>
    private static void PlayVfxOnBody(Creature target, string path, float heightRatio = 0.62f)
    {
        try
        {
            Control? container = target.GetVfxContainer();
            if (container == null) return;

            Vector2 position;
            JinAnimatedBody? body = JinAnimatedBody.Active;
            if (body != null && GodotObject.IsInstanceValid(body))
            {
                // 立绘原点在脚底，按身高比例往上挪
                position = body.GlobalPosition + new Vector2(0f, -body.TargetHeight * heightRatio);
            }
            else
            {
                NCreature? node = target.GetCreatureNode();
                if (node == null) return;
                position = node.VfxSpawnPosition;
            }

            VfxCmd.PlayVfx(position, path, container);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 身上特效播放失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>
    /// 场上「最靠右」的那只敌人的全局 X。多敌人时整段冲过全部敌人，
    /// 终点落在最右边那只的右侧；只有一个敌人时就是它自己的位置。
    /// </summary>
    private static float ComputeRightmostEnemyX(ICombatState? combatState)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        float fallback = body?.GlobalPosition.X ?? 0f;
        if (combatState == null) return fallback;

        float maxX = float.NegativeInfinity;
        foreach (Creature enemy in combatState.Enemies)
        {
            if (enemy.IsDead) continue;
            NCreature? node = enemy.GetCreatureNode();
            if (node == null) continue;
            maxX = Mathf.Max(maxX, node.GlobalPosition.X);
        }

        return float.IsNegativeInfinity(maxX) ? fallback : maxX;
    }

    private static void TryTeleportHome(JinAnimatedBody? body)
    {
        try
        {
            if (body != null && GodotObject.IsInstanceValid(body)) body.TeleportHome();
        }
        catch
        {
            // 还原位置失败也不能再抛
        }
    }

    private static bool IsInstantMode()
    {
        try
        {
            return SaveManager.Instance.PrefsSave.FastMode == FastModeType.Instant;
        }
        catch
        {
            return false;
        }
    }
}
