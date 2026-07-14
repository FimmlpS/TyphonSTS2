using BaseLib.Abstracts;

namespace Typhon.Scripts.Potions;

public abstract class AbstractTyphonPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath => $"res://Typhon/images/potion/{replaceID(Id.Entry.ToLowerInvariant())}.png";

    public override string? CustomPackedOutlinePath => $"res://Typhon/images/potion/{replaceID(Id.Entry.ToLowerInvariant())}.png";

    public string replaceID(string path)
    {
        return path.Replace("typhon-","");
    }
}