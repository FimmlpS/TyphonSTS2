using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class CollapsePower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    bool _onceApplied = false;

    public bool DeeperCurrent()
    {
        return Amount >= Owner.MaxHp;
    }

    public async Task OnceApply()
    {
        if(!_onceApplied && Amount >= Owner.CurrentHp)
        {
            _onceApplied = true;
            await ApplyParadigm(2);
        }
        else
        {
            return;
        }
    }

    public async Task ApplyParadigm(int count)
    {
        List<PowerModel> paradigmsToApply = TyphonHelper.GetUnappliedParadigms(Owner);
        if (Owner.CombatState != null)
        {
            Owner.CombatState.RunState.Rng.CombatTargets.Shuffle(paradigmsToApply);
            paradigmsToApply.StableShuffle(Owner.CombatState.RunState.Rng.CombatCardGeneration);
        }
        for(int i =0;i<count && i < paradigmsToApply.Count; i++)
        {
            await PowerCmd.Apply(paradigmsToApply[i], Owner, 1m, Owner, null);
        }
    }

    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if(Amount >= Owner.CurrentHp)
        {
            await ApplyParadigm(1);
        }
    }

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await OnceApply();

        if (DeeperCurrent())
        {
            await TriggerParadigmDeeper();
        }
    }

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if(creature!=Owner)
        {
            return;
        }

        await OnceApply();

        if (DeeperCurrent())
        {
            await TriggerParadigmDeeper();
        }
    }

    public override async Task AfterPowerAmountChanged(PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if(power == this)
        {
            await OnceApply();

            if (DeeperCurrent())
            {
                await TriggerParadigmDeeper();
            }
        }

        if (DeeperCurrent())
        {
            await TriggerSingleParadigmDeeper(power);
        }
    }

    public async Task TriggerSingleParadigmDeeper(PowerModel deeperPower)
    {
        if (deeperPower is IParadigmSubscriber paradigmSubscriber)
        {
            if(!paradigmSubscriber.Deepered())
            {
                await paradigmSubscriber.OnParadigmDeeper();
            }
        }
    }

    public async Task TriggerParadigmDeeper()
    {
        foreach(PowerModel power in Owner.Powers)
        {
            await TriggerSingleParadigmDeeper(power);
        }
    }
}