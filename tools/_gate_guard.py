import io
p = r"C:\dev\JinMod\JinModCode\Visuals\JinAnimatedBody.cs"
src = io.open(p, encoding="utf-8").read()

if "IsEnemyTurnStarted" not in src:
    # 1) 加 using
    if "using MegaCrit.Sts2.Core.Combat;" not in src:
        src = "using MegaCrit.Sts2.Core.Combat;\n" + src

    # 2) 只在敌人回合响应格挡变化（自己回合开始的护盾清零不算防御）
    old = """        else if (_lastBlock >= 0 && block < _lastBlock)
        {
            PlayOnce(Guards[Random.Shared.Next(Guards.Length)], restart: true);
        }"""
    new = """        else if (_lastBlock >= 0 && block < _lastBlock && IsEnemyTurn())
        {
            // 只有敌人回合里格挡减少才算「防御成功」；
            // 自己回合开始时护盾清零也会让格挡减少，那不算防御
            PlayOnce(Guards[Random.Shared.Next(Guards.Length)], restart: true);
        }"""
    assert old in src
    src = src.replace(old, new)

    # 3) 辅助方法
    helper = """
    private static bool IsEnemyTurn()
    {
        try
        {
            return CombatManager.Instance != null && CombatManager.Instance.IsEnemyTurnStarted;
        }
        catch
        {
            return false;
        }
    }

"""
    src = src.replace("    private void DetectCombatReaction()", helper + "    private void DetectCombatReaction()")

io.open(p, "w", encoding="utf-8", newline="").write(src)
print("trigger gated on enemy turn")