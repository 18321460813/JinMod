import io

# 1) ChillMechanics：施加冰寒时累加到目标身上
p = r"C:\dev\JinMod\JinModCode\Mechanics\ChillMechanics.cs"
src = io.open(p, encoding="utf-8").read()
old = """        // 被人工制品等抵消 → 不算「给予过冰寒」
        if (applied == null) return;"""
new = """        // 被人工制品等抵消 → 不算「给予过冰寒」
        if (applied == null) return;

        // 累计施加量（冰翼月鸣用来算额外伤害次数）
        await PowerCmd.Apply<ChillAppliedTotalPower>(choiceContext, target, layers, applier, source, silent: true);"""
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("ChillMechanics: 已记录累计冰寒")

# 2) OverloadMechanics：加入「结束超载」
p2 = r"C:\dev\JinMod\JinModCode\Mechanics\OverloadMechanics.cs"
s2 = io.open(p2, encoding="utf-8").read()
if "public static async Task End" not in s2:
    anchor = """    /// <summary>
    /// 卡牌悬浮时显示的「超载」关键词说明"""
    add = """    /// <summary>
    /// 主动结束超载：归还进入时获得的 2 点力量，然后清空超载回合数。
    /// </summary>
    public static async Task End(
        PlayerChoiceContext choiceContext,
        Creature owner,
        CardModel? source = null)
    {
        var overload = owner.GetPower<OverloadPower>();
        if (overload == null) return;

        var strength = owner.GetPower<StrengthPower>();
        if (strength != null)
        {
            await PowerCmd.ModifyAmount(choiceContext, strength, -2m, owner, source, silent: true);
        }

        await PowerCmd.ModifyAmount(choiceContext, overload, -overload.Amount, owner, source, silent: true);
    }

    /// <summary>
    /// 卡牌悬浮时显示的「超载」关键词说明"""
    assert anchor in s2
    s2 = s2.replace(anchor, add, 1)
    io.open(p2, "w", encoding="utf-8", newline="").write(s2)
    print("OverloadMechanics: 已加入 End()")