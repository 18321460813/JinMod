// 由 tools/generate_jin_dialogues.py 自动生成，请勿手改
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Ancients;

namespace JinMod.JinModCode.Patches;

internal static class JinAncientDialogueData
{
    public const string CharKey = "JINMOD-JIN_MOD";

    /// <summary>存在 ID → 三组对话（按 VisitIndex 0/1/2）。</summary>
    internal static readonly Dictionary<string, List<AncientDialogue>> Dialogues = new()
    {
        ["DARV"] = new List<AncientDialogue>   // 达弗
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "", "") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["NEOW"] = new List<AncientDialogue>   // 涅奥
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "", "") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["NONUPEIPE"] = new List<AncientDialogue>   // 诺奴佩普
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["OROBAS"] = new List<AncientDialogue>   // 欧洛巴斯
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "", "") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["PAEL"] = new List<AncientDialogue>   // 佩尔
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["TANX"] = new List<AncientDialogue>   // 坦克斯
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "", "") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "", "") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["TEZCATARA"] = new List<AncientDialogue>   // 特兹卡塔拉
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["THE_ARCHITECT"] = new List<AncientDialogue>   // 建筑师
        {
                new AncientDialogue("", "") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Architect },
                new AncientDialogue("", "", "", "") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "", "") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
        ["VAKUU"] = new List<AncientDialogue>   // 瓦库
        {
                new AncientDialogue("") { VisitIndex = 0, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("") { VisitIndex = 1, EndAttackers = ArchitectAttackers.Both },
                new AncientDialogue("", "", "") { VisitIndex = 2, EndAttackers = ArchitectAttackers.Both },
        },
    };
}
