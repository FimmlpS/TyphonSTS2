using MegaCrit.Sts2.Core.Entities.Powers;

namespace Typhon.Scripts.Powers;

public class CollapsePower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    
}