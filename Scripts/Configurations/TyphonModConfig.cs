using BaseLib.Config;
using Typhon.Scripts.Enums;

namespace Typhon.Scripts.Configurations;

internal class TyphonModConfig : SimpleModConfig
{
    public static TyphonSkins CurrentSkin {get;set;} = TyphonSkins.Default;
}