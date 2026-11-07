using BaseLib.Abstracts;
using JinMod.JinModCode.Extensions;
using Godot;

namespace JinMod.JinModCode.Character;

public class JinModCardPool : CustomCardPoolModel
{
    public override string Title => JinMod.CharacterId; //This is not a display name.
    
    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();


    /* These HSV values will determine the color of your card back.
    They are applied as a shader onto an already colored image,
    so it may take some experimentation to find a color you like.
    Generally they should be values between 0 and 1. */
    // 琴恩的卡框：深蓝（取外套的蓝）
    public override float H => 0.61f; //Hue; 0.61 = 蓝
    public override float S => 0.80f; //Saturation
    public override float V => 1.00f; //Brightness
    
    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load JinMod/images/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
    }*/

    //Color of small card icons
    public override Color DeckEntryCardColor => new("ffffff");
    
    public override bool IsColorless => false;
}