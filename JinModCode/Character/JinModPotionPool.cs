using BaseLib.Abstracts;
using JinMod.JinModCode.Extensions;
using Godot;

namespace JinMod.JinModCode.Character;

public class JinModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => JinMod.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}