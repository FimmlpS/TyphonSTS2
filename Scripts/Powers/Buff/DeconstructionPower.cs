using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Powers;

public class DeconstructionPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await CardPileCmd.Draw(new HookPlayerChoiceContext(Owner.Player, LocalContext.NetId.Value, GameActionType.Combat), Amount, Owner.Player);
    }

    public override async Task BeforePowerAmountChanged(PowerModel power, decimal amount, Creature target, Creature? applier, CardModel? cardSource)
    {
        if (target != Owner)
        {
            return;
        }
        if(Owner.Player == null)
        {
            return;
        }
        if (!target.Powers.Contains(power))
        {
            Flash();
            await CardPileCmd.Draw(new HookPlayerChoiceContext(Owner.Player, LocalContext.NetId.Value, GameActionType.Combat), Amount, Owner.Player);
        }
    }
}