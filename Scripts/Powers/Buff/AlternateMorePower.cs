using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
            PlayerChoiceContext context = new HookPlayerChoiceContext(Owner.Player,LocalContext.NetId.Value,GameActionType.Combat);
            await PowerCmd.ModifyAmount(context,this, -_reduceAmount, Owner, null);
            _reduceAmount = 0;
        }
    }
}