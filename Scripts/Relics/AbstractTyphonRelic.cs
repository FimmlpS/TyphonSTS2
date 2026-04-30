using BaseLib.Abstracts;

namespace Typhon.Scripts.Relics;

public abstract class AbstractTyphonRelic : CustomRelicModel
{
    // 小图标
    public override string PackedIconPath => $"res://Typhon/images/relic/{replaceID(Id.Entry.ToLowerInvariant())}.png";
    // 轮廓图标
    protected override string PackedIconOutlinePath => $"res://Typhon/images/relic/{replaceID(Id.Entry.ToLowerInvariant())}.png";
    // 大图标
    protected override string BigIconPath => $"res://Typhon/images/relic/{replaceID(Id.Entry.ToLowerInvariant())}.png";

    public string replaceID(string path)
    {
        return path.Replace("typhon-","");
    }
}