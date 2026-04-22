using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Powers;

public class AlternateMorePower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public void ReadyToReduce(int reduceAmount)
    {
        _reduceAmount+=reduceAmount;
    }

    int _reduceAmount;

    public override async Task AfterModifyingCardPlayCount(CardModel card)
    {
        if (_reduceAmount > 0)
        {
            await PowerCmd.ModifyAmount(this, -_reduceAmount, Owner, null);
            _reduceAmount = 0;
        }
    }
}