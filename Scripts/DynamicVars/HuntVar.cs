using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts.DynamicVars;

public class HuntVar : DynamicVar
{
    public const string HuntDynamicName = "Typhon_Hunt";

    public HuntVar(decimal baseValue) : base(HuntDynamicName,baseValue){}

    public override void SetOwner(AbstractModel owner)
    {
        base.SetOwner(owner);
        if(owner is CardModel)
        {
            HuntField.SetHuntNumber((CardModel)owner,IntValue);
        }
    }
}