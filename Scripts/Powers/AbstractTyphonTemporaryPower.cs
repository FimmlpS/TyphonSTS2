using BaseLib.Abstracts;

namespace Typhon.Scripts.Powers;

public abstract class AbstractTyphonTemporaryPower : CustomTemporaryPowerModel
{
    public override string? CustomPackedIconPath => $"res://Typhon/images/powers/{replaceID(Id.Entry.ToLowerInvariant())}.png";
    public override string? CustomBigIconPath => $"res://Typhon/images/powers/{replaceID(Id.Entry.ToLowerInvariant())}.png";

    public string replaceID(string path)
    {
        return path.Replace("typhon-","");
    }
}