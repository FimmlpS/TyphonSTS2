using MegaCrit.Sts2.Core.Entities.Powers;

namespace Typhon.Scripts.Powers;

public class MirrorTheoryPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;
}