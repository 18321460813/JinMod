import io

# ---------- 1) QuickCancel：卡面按是否升级显示不同范围 ----------
p = r"C:\dev\JinMod\JinModCode\Cards\QuickCancel.cs"
src = io.open(p, encoding="utf-8").read()

old = """    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];"""
new = """    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    /// <summary>
    /// 卡面里的「一名敌人 / 所有敌人」随升级变化。
    /// 用变量而不是把两句话都写进文本，升级后卡面会自动变成「所有敌人」。
    /// </summary>
    protected override void AddExtraArgsToDescription(MegaCrit.Sts2.Core.Localization.LocString description)
    {
        base.AddExtraArgsToDescription(description);
        description.Add("Scope", IsUpgraded ? "所有敌人" : "一名敌人");
    }"""
assert old in src
src = src.replace(old, new)
io.open(p, "w", encoding="utf-8", newline="").write(src)
print("QuickCancel: 已加入范围变量")

# ---------- 2) 对话：没有精确匹配时不要返回空 ----------
p2 = r"C:\dev\JinMod\JinModCode\Patches\JinDialoguePriorityPatch.cs"
s2 = io.open(p2, encoding="utf-8").read()
old2 = """            // 优先：VisitIndex 正好等于「该角色到访次数」的那一组
            var exact = list.Where(d => d.VisitIndex == charVisits).ToList();
            if (exact.Count > 0)
            {
                __result = exact;
            }"""
new2 = """            // 优先：VisitIndex 正好等于「该角色到访次数」的那一组
            var exact = list.Where(d => d.VisitIndex == charVisits).ToList();
            if (exact.Count > 0)
            {
                __result = exact;
                return;
            }

            // 没有精确匹配（到访次数超过我们写好的组数）→ 退回最后一组
            // 绝不能返回空：建筑师的 WinRun() 会在 Dialogue 为 null 时抛异常，导致事件卡死
            var fallback = list.OrderBy(d => d.VisitIndex ?? 0).LastOrDefault();
            if (fallback != null)
            {
                __result = new[] { fallback };
            }"""
assert old2 in s2
s2 = s2.replace(old2, new2)
io.open(p2, "w", encoding="utf-8", newline="").write(s2)
print("对话补丁：已加入兜底")