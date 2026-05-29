using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Powers;

public class DeconstructionPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if(Owner.Player == null)
        {
            return;
        }
        await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), Amount, Owner.Player);
    }

    int _drawnAmount = 0;

    public int DrawnAmount
    {
        set
        {
            AssertMutable();
            _drawnAmount = value;
        }
        get
        {
            return _drawnAmount;
        }
    }

    public override Task BeforePowerAmountChanged(PowerModel power, decimal amount, Creature target, Creature? applier, CardModel? cardSource)
    {
        if (target != Owner)
        {
            return Task.CompletedTask;
        }
        if(Owner.Player == null)
        {
            return Task.CompletedTask;
        }
        if (!target.Powers.Contains(power))
        {
            Flash();
            DrawnAmount++;
        }
        return Task.CompletedTask;
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power.Owner != Owner)
        {
            return;
        }
        if(Owner.Player == null)
        {
            return;
        }
        if (DrawnAmount>0)
        {
            DrawnAmount--;
            await CardPileCmd.Draw(choiceContext, Owner.Player);
        }
    }
}