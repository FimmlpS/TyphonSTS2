using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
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

    private class Data
    {
        public List<Boolean> _onceApplied = [false,false,false];
    }

    protected override object? InitInternalData()
    {
        return new Data();
    }

    public bool DeeperCurrent()
    {
        return Amount >= Owner.MaxHp;
    }

    public async Task OnceApply(PlayerChoiceContext choiceContext)
    {
        Data internalData = GetInternalData<Data>();
        if(!internalData._onceApplied[0] && Amount >= Owner.CurrentHp/2)
        {
            internalData._onceApplied[0] = true;
            await ApplyParadigm(choiceContext,1);
        }
        if(!internalData._onceApplied[1] && Amount >= Owner.CurrentHp)
        {
            internalData._onceApplied[1] = true;
            await ApplyParadigm(choiceContext,1);
        }
        if(!internalData._onceApplied[2] && Amount >= Owner.CurrentHp*2)
        {
            internalData._onceApplied[2] = true;
            await ApplyParadigm(choiceContext,2);
        }
    }

    public async Task ApplyParadigm(PlayerChoiceContext choiceContext,int count)
    {
        List<PowerModel> paradigmsToApply = TyphonHelper.GetUnappliedParadigms(Owner);
        if (Owner.CombatState != null)
        {
            Owner.CombatState.RunState.Rng.CombatTargets.Shuffle(paradigmsToApply);
            paradigmsToApply.StableShuffle(Owner.CombatState.RunState.Rng.CombatCardGeneration);
        }
        for(int i =0;i<count && i < paradigmsToApply.Count; i++)
        {
            await PowerCmd.Apply(choiceContext,paradigmsToApply[i], Owner, 1m, Owner, null);
        }
    }

    // public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    // {
    //     if(Amount >= Owner.CurrentHp)
    //     {
    //         await ApplyParadigm(choiceContext,1);
    //     }
    // }

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        PlayerChoiceContext context = new HookPlayerChoiceContext(Owner.Player,LocalContext.NetId.Value,GameActionType.Combat);
        await OnceApply(context);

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

        PlayerChoiceContext context = new HookPlayerChoiceContext(Owner.Player,LocalContext.NetId.Value,GameActionType.Combat);
        await OnceApply(context);

        if (DeeperCurrent())
        {
            await TriggerParadigmDeeper();
        }
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if(power == this)
        {
            await OnceApply(choiceContext);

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