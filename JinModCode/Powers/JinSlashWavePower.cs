using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using JinMod.JinModCode.Cards;

namespace JinMod.JinModCode.Powers;

/// <summary>
/// Jin斩波造成的「本回合失力」（参考原版「星灭」的 DyingStarPower）。
/// 和吹雪的 BlizzardPower 同源：继承 TemporaryStrengthPower，IsPositive = false，
/// 回合结束会把这份力量还回去。
/// </summary>
public class JinSlashWavePower : TemporaryStrengthPower, ICustomModel
{
    public override AbstractModel OriginModel => ModelDb.Card<JinSlashWave>();

    protected override bool IsPositive => false;
}
