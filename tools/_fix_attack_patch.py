import io
p = r"C:\dev\JinMod\JinModCode\Patches\JinAttackAnimPatch.cs"
src = io.open(p, encoding="utf-8").read()

old = """    [HarmonyPostfix]
    public static void Postfix(CardModel? cardSource)
    {
        if (cardSource == null) return;
        if (cardSource.Owner?.Character is not Character.JinMod) return;

        JinAnimatedBody.Active?.PlayAttack();
    }"""
new = """    [HarmonyPostfix]
    public static void Postfix(IEnumerable<Creature>? targets, CardModel? cardSource)
    {
        if (cardSource == null) return;
        if (cardSource.Owner?.Character is not Character.JinMod) return;

        // 只有「打向敌人」的伤害才算攻击动作。
        // 敌人攻击我们时，某些路径也会带上玩家的牌作为来源，所以必须校验目标。
        if (targets == null) return;
        bool hitEnemy = false;
        foreach (Creature t in targets)
        {
            if (t == null || t.IsDead) continue;
            if (t.Monster != null) { hitEnemy = true; break; }
        }
        if (!hitEnemy) return;

        JinAnimatedBody.Active?.PlayAttack();
    }"""
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("target check added")