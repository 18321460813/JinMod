using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Rooms;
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
            Creature? attacker = StanceMechanics.FindAttackingEnemyForAnimation(combatState);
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
            try { body.PlayIdle(); } catch { }
            if (onStrike != null)
            {
                try { await onStrike(); }
                catch (Exception e) { MainFile.Logger.Warn($"[JinMod] 极速模式结算失败：{e.Message}"); }
            }
            return;
        }

        try
        {
            body.IsPerformingMove = true;

            // ---- 1+2. 架势与怪物出手「同时」开始 ----
            // 出牌瞬间卡牌就已经起手了；这里不再等架势播完，怪物动画和架势一起走。
            // 只有调试指令（没提前起手）才在这里补一次架势。
            if (!parryAlreadyPlaying)
            {
                body.PlayVoidSnowstormParry();
            }

            Creature? attacker = StanceMechanics.FindAttackingEnemyForAnimation(combatState);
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
            // 冲刺前先朝目标（多单位时也按实际位置转）
            body.SetFacingTowards(enemyX);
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
        finally
        {
            if (BodyAlive(body)) body.EndPerformingMove(playIdle: false);
        }
    }

    private static bool BodyAlive(JinAnimatedBody body)
        => body != null && GodotObject.IsInstanceValid(body) && body.IsInsideTree();

    /// <summary>
    /// 虚空刃雪风 · 超载（五闪）整段演出。
    ///
    /// 编排（和设计稿一一对应）：
    ///   1. 架势（jn432 00~02）与怪物出手同时开始，等它挥完 → 斩击/格挡特效（当身成立）
    ///   2. 五轮：拔刀（第 1 轮 jn433 00~13，其余 jn433 02~05）→ 闪（穿身）
    ///      每轮穿身的瞬间把琴恩瞬移到敌人另一侧、翻面朝怪、结算 1 点伤害
    ///   3. 第 5 轮没有专属闪帧：拔刀末帧 → 收刀首帧之间瞬穿（同样 1 点）
    ///   4. 收刀（jn414 09~14，jn414_10 定格 7 帧）：定格里那一记 15 点伤害
    ///   5. 演完直接瞬移回出牌前的位置，并重新朝向敌人
    /// </summary>
    public static async Task PlayVoidSnowstormOdAsync(Creature owner, ICombatState? combatState,
        Func<int, Task>? onPass = null, Func<Task>? onBigHit = null,
        bool parryAlreadyPlaying = false, Task? windup = null)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null || !GodotObject.IsInstanceValid(body)) return;

        if (IsInstantMode())
        {
            MainFile.Logger.Info("[JinMod] 虚空刃雪风·超载：极速模式，跳过演出只结算伤害");
            try { body.PlayIdle(); } catch { }
            try
            {
                if (onPass != null)
                {
                    for (int i = 1; i <= 5; i++) await onPass(i);
                }
                if (onBigHit != null) await onBigHit();
            }
            catch (Exception e)
            {
                MainFile.Logger.Warn($"[JinMod] 极速模式结算失败：{e.Message}");
            }
            return;
        }

        try
        {
            body.IsPerformingMove = true;

            // ---- 1. 架势（出牌瞬间已起手的话这里不重复）+ 怪物出手 ----
            if (!parryAlreadyPlaying) body.PlayVoidOdStance();

            Creature? attacker = StanceMechanics.FindAttackingEnemy(combatState);
            // 演出只看「没被冻结的第一个攻击者」；attacker 仍用于决定落点/朝向
            Creature? animAttacker = StanceMechanics.FindAttackingEnemyForAnimation(combatState);
            Task? attack = windup;
            if (attack == null && animAttacker != null && animAttacker.GetCreatureNode() != null)
            {
                attack = CreatureCmd.TriggerAnim(animAttacker, "Attack", AttackWindupNormal);
            }

            if (attack != null)
            {
                await attack;
                if (!BodyAlive(body)) return;

                PlayVfxOnBody(owner, "vfx/vfx_attack_slash");
                await Cmd.CustomScaledWait(0.12f, 0.18f);
                PlayVfxOnBody(owner, "vfx/vfx_block");
                await Cmd.CustomScaledWait(0.25f, 0.4f);
            }

            if (!BodyAlive(body)) return;

            // ---- 2. 目标与落点 ----
            Creature? target = attacker ?? FindRightmostEnemy(combatState);
            float enemyX = target != null ? GlobalXOf(target) : body.GlobalPosition.X;
            float offset = body.OdPassOffset;
            const int passes = 5;

            // ---- 往哪边闪：由「有几个单位要打」决定 ----
            //   两个单位都有攻击意图（帝皇蟹两只钳子）→ 按琴恩当前朝向释放，不强行回头
            //   只有一个 → 朝那个单位
            //   都没有 → 保持当前朝向
            var attackers = StanceMechanics.FindAttackingEnemies(combatState);
            bool goingRight;
            if (attackers.Count >= 2)
            {
                goingRight = body.IsFacingRight;
            }
            else if (attacker != null && attacker.GetCreatureNode() != null)
            {
                goingRight = GlobalXOf(attacker) >= body.GlobalPosition.X;
            }
            else
            {
                goingRight = body.IsFacingRight;
            }

            body.SetFacingRight(goingRight);
            MainFile.Logger.Info($"[JinMod] 虚空刃雪风·超载：攻击意图 {attackers.Count} 个，朝{(goingRight ? "右" : "左")}释放");

            for (int i = 1; i <= passes; i++)
            {
                if (!BodyAlive(body)) return;

                // 二~五闪加速：只作用于「拔刀 + 穿身」，一闪与收刀保持原速
                float fast = i >= 2 ? body.OdFastScale : 1f;

                // 闪完之后先保持背对敌人：转向放到「下一次拔刀的第一帧」
                string drawAnim = i == 1 ? "void_od_draw1" : "void_od_draw2";
                if (i == 1) body.PlayVoidOdDraw1();
                else body.PlayVoidOdDraw2(fast);

                // 拔刀第一帧：从第二刀起翻一次身（穿到对面之后翻回来正好又朝怪）
                if (i > 1) body.FlipFacing();
                body.ClearTrail();

                float drawSeconds = body.DurationOf(drawAnim) / fast;
                await Cmd.CustomScaledWait(drawSeconds, drawSeconds);
                if (!BodyAlive(body)) return;

                // 终点固定：奇数闪贴「朝向那一侧的边框」，偶数闪到画布中央
                float borderX = goingRight ? body.RightBorderViewportX : body.LeftBorderViewportX;
                float wantViewport = (i % 2 == 1)
                    ? borderX
                    : body.ViewportWidth * 0.5f;

                float targetX;
                if (float.IsNaN(wantViewport) || wantViewport <= 1f)
                {
                    // 拿不到视口尺寸时退回「敌人中心 ± 偏移」
                    float side = Mathf.Sign(body.GlobalPosition.X - enemyX);
                    if (Mathf.Abs(side) < 0.01f) side = -1f;
                    targetX = body.LocalXFor(enemyX) - side * offset;
                }
                else
                {
                    targetX = body.LocalXForViewportX(wantViewport);
                }

                if (i < passes)
                {
                    // ---- 闪：穿身 ----
                    float flashSeconds = body.DurationOf("void_od_flash") / fast;
                    int index = i;
                    body.PlayVoidOdFlash(fast);
                    await body.CrossToAsync(targetX, flashSeconds, flashSeconds * 0.5f, async () =>
                    {
                        // 落地不转身：保持拔刀时的朝向，穿过去之后自然就是背对敌人
                        body.ClearTrail();   // 穿身落地这一刻不留旧帧
                        if (onPass != null) await onPass(index);
                    });
                }
                else
                {
                    // ---- 五闪：拔刀末帧 → 收刀首帧之间瞬穿，没有专属帧 ----
                    body.Position = new Vector2(targetX, body.Position.Y);
                    // 落地反向：左右两侧同一个开关，左右两套演出完全镜像
                    if (body.OdEndFlip) body.FlipFacing();
                    body.ClearTrail();

                    if (onPass != null)
                    {
                        try { await onPass(i); }
                        catch (Exception e) { MainFile.Logger.Warn($"[JinMod] 五闪结算失败（已忽略）：{e.Message}"); }
                    }

                    if (!BodyAlive(body)) return;

                    // ---- 收刀：jn414_11 开头那一记 15 点 ----
                    float endSeconds = body.DurationOf("void_od_end");
                    int frames = JinAnimatedBody.FramesOf("void_od_end");
                    int bigFrame = Mathf.Clamp(body.OdBigHitFrame, 1, Mathf.Max(1, frames - 1));
                    // 「播放这一帧的同时」= 这一帧刚开始的那一刻，取上一帧的结束时间
                    float bigAt = body.TimeOfFrameEnd("void_od_end", bigFrame - 1);

                    body.PlayVoidOdEnd();
                    await Cmd.CustomScaledWait(bigAt, bigAt);
                    if (!BodyAlive(body)) return;

                    if (target != null) PlayVfxOnBody(target, "vfx/vfx_attack_slash");

                    if (onBigHit != null)
                    {
                        try { await onBigHit(); }
                        catch (Exception e) { MainFile.Logger.Warn($"[JinMod] 收刀结算失败（已忽略）：{e.Message}"); }
                    }

                    float rest = endSeconds - bigAt;
                    if (rest > 0.02f) await Cmd.CustomScaledWait(rest, rest);
                }
            }

            // ---- 5. 回原位，并保持「刚打完的那个方向」 ----
            // 不能按 attacker 的方位回正：帝皇蟹两只钳子时 attacker 可能是反侧那只，
            // 会把刚收完刀的朝向又翻过去。
            if (BodyAlive(body))
            {
                body.TeleportHome();
                body.SetFacingRight(goingRight);
                // 收刀播完就回待机（中间几段都是 hold 住的，不会自己回站姿）
                body.PlayIdle();
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 虚空刃雪风·超载演出异常（已忽略）：{e.Message}");
            try { JinAnimatedBody.Active?.PlayIdle(); } catch { }
            TryTeleportHome(body);
        }
        finally
        {
            if (BodyAlive(body)) body.EndPerformingMove(playIdle: false);
        }
    }

    /// <summary>
    /// 冰翼月鸣：起手（举刀）→ N 刀连斩（每刀结算一次伤害）→ 收尾。
    /// hits = 1 + 对该敌人累计施加过的冰寒层数，所以连斩次数是活的。
    /// </summary>
    public static async Task PlayIceWingAsync(Creature owner, ICombatState? combatState,
        Creature? target, int hits, Func<int, Task>? onHit = null)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null || !GodotObject.IsInstanceValid(body)) return;

        int n = Mathf.Max(1, hits);

        if (IsInstantMode())
        {
            MainFile.Logger.Info("[JinMod] 冰翼月鸣：极速模式，跳过演出只结算伤害");
            try { body.PlayIdle(); } catch { }
            if (onHit != null)
            {
                try
                {
                    for (int i = 0; i < n; i++) await onHit(i);
                }
                catch (Exception e) { MainFile.Logger.Warn($"[JinMod] 极速模式结算失败：{e.Message}"); }
            }
            return;
        }

        try
        {
            body.IsPerformingMove = true;

            // 打谁朝谁
            if (target != null)
            {
                NCreature? node = target.GetCreatureNode();
                if (node != null) body.SetFacingTowards(node.GlobalPosition.X);
            }

            float total = body.DurationOf("ice_wing");
            body.PlayIceWing();
            body.ClearTrail();


            // 整段期间压住通用攻击动作，免得 23 帧里又插一段 attack 进来（那才像「两套动作」）
            try { body.SuppressGenericAttack(total + 0.3f); } catch { }

            // 伤害点：23 帧里 05~21 是斩击段，把它按 22%~92% 均匀铺开
            float first = total * 0.22f;
            float last = total * 0.92f;

            double started = Time.GetTicksMsec() / 1000.0;
            for (int i = 0; i < n; i++)
            {
                float at = n == 1
                    ? (first + last) * 0.5f
                    : Mathf.Lerp(first, last, (float)i / (n - 1));

                float elapsed = (float)(Time.GetTicksMsec() / 1000.0 - started);
                float wait = at - elapsed;
                if (wait > 0.001f) await Cmd.CustomScaledWait(wait, wait);
                if (!BodyAlive(body)) return;

                if (target != null) PlayVfxOnBody(target, "vfx/vfx_attack_slash");

                if (onHit != null)
                {
                    try { await onHit(i); }
                    catch (Exception e) { MainFile.Logger.Warn($"[JinMod] 冰翼月鸣第 {i + 1} 段结算失败（已忽略）：{e.Message}"); }
                }
            }

            float remain = total - (float)(Time.GetTicksMsec() / 1000.0 - started);
            // 这里很可能刚把最后一只怪打死、战斗已经进入结束流程；仍要把收尾演完
            if (remain > 0.02f) await Cmd.CustomScaledWait(remain, remain, ignoreCombatEnd: true);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 冰翼月鸣演出异常（已忽略）：{e.Message}");
        }
        finally
        {
            if (BodyAlive(body))
            {
                body.EndPerformingMove();
            }
        }
    }
    /// <summary>已经为哪一场战斗播过开场（重进战斗会重播）。</summary>
    private static object? _bossIntroPlayedFor;

    /// <summary>
    /// BOSS 战开场：每层 BOSS 战开场播一次（精英 / 普通战斗不播）。
    /// 由立绘 _Ready 触发，和战斗流程并行，不阻塞出牌。
    /// </summary>
    public static async Task PlayBossIntroIfBossAsync()
    {
        try
        {
            CombatManager? cm = CombatManager.Instance;
            CombatState? state = cm?.DebugOnlyGetState();
            if (state?.RunState?.CurrentRoom is not CombatRoom room) return;
            if (room.RoomType != RoomType.Boss) return;
            if (ReferenceEquals(_bossIntroPlayedFor, state)) return;

            JinAnimatedBody? body = JinAnimatedBody.Active;
            if (body == null || !GodotObject.IsInstanceValid(body)) return;

            _bossIntroPlayedFor = state;
            MainFile.Logger.Info("[JinMod] BOSS 战开场：开演");
            await PlayBossIntroSequenceAsync(body);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] BOSS 战开场检查失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>
    /// BOSS 战开场演出（不阻塞战斗流程）。
    ///
    ///   0.00s  琴恩「等待」循环；冰剑还没出现
    ///   3.00s  冰剑开始生成（5 帧），播完停在最后一帧
    ///   5.75s  拔剑1（7 帧）
    ///   6.33s  拔剑2（8 帧）开始；同一刻冰剑开始碎裂（4 帧）
    ///   6.67s  冰剑碎裂播完 → 消失
    ///   7.00s  拔剑2 播完 → 回待机
    /// </summary>
    public static async Task PlayBossIntroSequenceAsync(JinAnimatedBody body)
    {
        float draw1 = body.DurationOf("intro_draw1");
        float draw2 = body.DurationOf("intro_draw2");
        float breakSec = body.IceSwordDuration("ice_sword_break");
        float iceDelay = Mathf.Max(0f, body.IntroIceDelay);
        float drawDelay = Mathf.Max(iceDelay, body.IntroDrawDelay);

        try
        {
            body.IsPerformingMove = true;
            body.PlayIntroWait();

            // ① 站定，等冰剑生成
            if (iceDelay > 0.01f) await Cmd.CustomScaledWait(iceDelay, iceDelay, ignoreCombatEnd: true);
            if (!BodyAlive(body)) return;
            body.ShowIceSwordForm();

            // ② 冰剑成型后停住，等拔剑的时刻
            float rest = Mathf.Max(0f, drawDelay - iceDelay);
            if (rest > 0.01f) await Cmd.CustomScaledWait(rest, rest, ignoreCombatEnd: true);
            if (!BodyAlive(body)) return;

            // ③ 拔剑1
            body.PlayIntroDraw1();
            await Cmd.CustomScaledWait(draw1, draw1, ignoreCombatEnd: true);
            if (!BodyAlive(body)) return;

            // ④ 拔剑2 与冰剑碎裂同一刻开始
            body.PlayIntroDraw2();
            body.PlayIceSwordBreak();
            await Cmd.CustomScaledWait(breakSec, breakSec, ignoreCombatEnd: true);
            body.HideIceSword();

            // ⑤ 拔剑2 的剩下部分
            float tail = Mathf.Max(0f, draw2 - breakSec);
            if (tail > 0.01f) await Cmd.CustomScaledWait(tail, tail, ignoreCombatEnd: true);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] BOSS 战开场演出异常（已忽略）：{e.Message}");
        }
        finally
        {
            try { body.HideIceSword(); } catch { }
            if (BodyAlive(body)) body.EndPerformingMove();
        }
    }

    /// <summary>炼狱冰夜：冻结绑定的那一帧（0 基）：jn450_18。</summary>
    private const int PurgatoryFreezeFrame = 18;

    /// <summary>等到「从 animStartAt 起算的第 target 秒」那一刻；用绝对时间点算剩余量，避免串行累加。</summary>
    private static async Task WaitUntilAnimTime(float target, double animStartAt)
    {
        try
        {
            float elapsed = (float)(Time.GetTicksMsec() / 1000.0 - animStartAt);
            float remain = target - elapsed;
            if (remain > 0.02f)
            {
                await Cmd.CustomScaledWait(remain, remain, ignoreCombatEnd: true);
            }
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 等待演出时间点失败（已忽略）：{e.Message}");
        }
    }

    /// <summary>
    /// 炼狱冰夜：起手（jn450 00~21）→ 吊在剑上随机抖动约 1.5 秒 → 收尾（21~37）。
    /// 冻结绑定在起手第 18 帧（jn450_18）播到的那一刻（onFreeze，每次演出只触发一次）；
    /// 斩杀仍然绑定在收尾 29add04 那一帧（onEffect，时机不变）。
    /// 抖动段只在 19/20/21 三帧里随机换，同一时刻只有一帧。
    /// </summary>
    public static async Task PlayPurgatoryNightAsync(Creature owner, ICombatState? combatState,
        Func<Task>? onEffect = null, Func<Task>? onFreeze = null)
    {
        JinAnimatedBody? body = JinAnimatedBody.Active;
        if (body == null || !GodotObject.IsInstanceValid(body))
        {
            if (onFreeze != null) await onFreeze();
            if (onEffect != null) await onEffect();
            return;
        }

        if (IsInstantMode())
        {
            MainFile.Logger.Info("[JinMod] 炼狱冰夜：极速模式，跳过演出直接结算");
            try { body.PlayIdle(); } catch { }
            if (onFreeze != null) await onFreeze();
            if (onEffect != null) await onEffect();
            return;
        }

        try
        {
            body.IsPerformingMove = true;
            try { body.ClearTrail(); } catch { }

            // ---- 1. 起手 00~21 ----
            double animStartAt = Time.GetTicksMsec() / 1000.0;
            body.PlayPurgatoryNight();
            float intro = body.DurationOf("purgatory_night");
            try { body.SuppressGenericAttack(intro + 0.3f); } catch { }

            // 冻结与第 18 帧（jn450_18）绑定：该帧第一次出现的那一刻结算
            float freezeAt = body.TimeOfFrameEnd("purgatory_night", PurgatoryFreezeFrame - 1);
            await WaitUntilAnimTime(freezeAt, animStartAt);
            if (!BodyAlive(body)) return;

            if (onFreeze != null)
            {
                try { await onFreeze(); }
                catch (Exception e) { MainFile.Logger.Warn($"[JinMod] 炼狱冰夜冻结结算失败（已忽略）：{e.Message}"); }
            }

            // 起手剩下的部分播完（用绝对时间点，避免两次等待串行累加）
            await WaitUntilAnimTime(intro, animStartAt);
            if (!BodyAlive(body)) return;

            // ---- 2. 定格随机抖动（19/20/21）----
            float hold = body.PurgatoryHoldSeconds;
            body.BeginFrameFlicker("purgatory_night", 19, 21, body.FlickerInterval);
            await Cmd.CustomScaledWait(hold, hold, ignoreCombatEnd: true);
            if (BodyAlive(body)) body.EndFrameFlicker();
            if (!BodyAlive(body)) return;

            // ---- 3. 收尾 21~37 ----
            // 片内第 9~12 张是 jn450_29add01~04（插在 29 和 30 之间）；
            // 第 12 张 = 29add04，它出现的那一刻结算卡牌效果，
            // 然后靠 9 个重复帧定格 1 秒（10fps 下 10 帧 = 1.0s），再继续 30~37。
            body.PlayPurgatoryNightEnd();
            float tail = body.DurationOf("purgatory_night_end");
            float effectAt = body.TimeOfFrameEnd("purgatory_night_end", 11);   // 29add04 出现的那一瞬

            await Cmd.CustomScaledWait(effectAt, effectAt, ignoreCombatEnd: true);
            if (!BodyAlive(body)) return;

            // 收尾「斩杀触发」的那一帧：播第二段台词
            try { body.PlayVoiceKey("purgatory_night_b"); } catch { }

            if (onEffect != null)
            {
                try { await onEffect(); }
                catch (Exception e) { MainFile.Logger.Warn($"[JinMod] 炼狱冰夜结算失败（已忽略）：{e.Message}"); }
            }

            float remain = tail - effectAt;
            // 这里很可能刚把最后一只怪打死、战斗已经进入结束流程；仍要把收尾演完
            if (remain > 0.02f) await Cmd.CustomScaledWait(remain, remain, ignoreCombatEnd: true);
        }
        catch (Exception e)
        {
            MainFile.Logger.Warn($"[JinMod] 炼狱冰夜演出异常（已忽略）：{e.Message}");
        }
        finally
        {
            if (BodyAlive(body))
            {
                body.EndFrameFlicker();
                body.EndPerformingMove();
            }
        }
    }

    /// <summary>场上最靠右的敌人（没有攻击意图时的兜底目标）。</summary>
    private static Creature? FindRightmostEnemy(ICombatState? combatState)
    {
        if (combatState == null) return null;
        Creature? best = null;
        float maxX = float.NegativeInfinity;
        foreach (Creature enemy in combatState.Enemies)
        {
            if (enemy.IsDead) continue;
            NCreature? node = enemy.GetCreatureNode();
            if (node == null) continue;
            if (node.GlobalPosition.X > maxX)
            {
                maxX = node.GlobalPosition.X;
                best = enemy;
            }
        }
        return best;
    }

    private static float GlobalXOf(Creature creature)
    {
        NCreature? node = creature.GetCreatureNode();
        return node != null ? node.GlobalPosition.X : 0f;
    }

    /// <summary>
    /// 把特效放在「指定生物」身上。
    ///
    /// 琴恩用的是自定义立绘（原点在脚底），必须按身高把坐标往上抬；
    /// 其它生物（敌人）**不能**借用琴恩的坐标，否则会出现
    /// 「怪物受击特效出现在琴恩身上」，所以交给引擎的 PlayOnCreatureCenter 按它自己的节点居中放。
    /// </summary>
    private static void PlayVfxOnBody(Creature target, string path, float heightRatio = 0.62f)
    {
        try
        {
            JinAnimatedBody? body = JinAnimatedBody.Active;
            bool onJin = body != null && GodotObject.IsInstanceValid(body) && ReferenceEquals(target, body.Entity);

            if (!onJin)
            {
                // 敌人：用它自己的节点居中，绝不用琴恩的位置
                VfxCmd.PlayOnCreatureCenter(target, path);
                return;
            }

            Control? container = target.GetVfxContainer();
            if (container == null) return;

            // 立绘原点在脚底，按身高比例往上挪
            Vector2 position = body!.GlobalPosition + new Vector2(0f, -body.TargetHeight * heightRatio);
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

    public static bool IsInstantMode()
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
