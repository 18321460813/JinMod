import io

# ---------- 1) 拔刀格挡：基础费用 1 → 2（升级 -1 → 1）----------
p = r"C:\dev\JinMod\JinModCode\Cards\BladeDrawGuard.cs"
s = io.open(p, encoding="utf-8").read()
s = s.replace(
    "public BladeDrawGuard() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)",
    "public BladeDrawGuard() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)")
s = s.replace("/// 拔刀格挡。1 费能力，罕见。", "/// 拔刀格挡。2(1) 费能力，罕见。")
s = s.replace("/// 升级：费用变为 0。", "/// 升级：费用变为 1。")
io.open(p, "w", encoding="utf-8", newline="").write(s)
print("拔刀格挡：费用 2(1)")

# ---------- 2) 裂冰：罕见 → 稀有 ----------
p2 = r"C:\dev\JinMod\JinModCode\Cards\ShatterIce.cs"
s2 = io.open(p2, encoding="utf-8").read()
s2 = s2.replace(
    "public ShatterIce() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)",
    "public ShatterIce() : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)")
s2 = s2.replace("/// 裂冰。0 费攻击，罕见。", "/// 裂冰。0 费攻击，稀有。")
io.open(p2, "w", encoding="utf-8", newline="").write(s2)
print("裂冰：稀有度改为稀有")