using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Powers;

public class TraumaPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    public override int DisplayAmount => Amount * 25;

    private class Data
    {
        public CardPlay? cardPlayToModify;

        public int amountWhenPlayStarted;
    }

    protected override object? InitInternalData()
    {
        return new Data();
    }

    private bool IsApplierDeal(Creature? dealer)
    {
        if(dealer != Applier && Applier!=null && Applier.IsAlive)
        {
            return false;
        }
        return true;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card?.Type == CardType.Attack && IsApplierDeal(cardPlay.Card.Owner.Creature))
        {
            if(cardPlay.Target == Owner || cardPlay.Card.TargetType == TargetType.AllEnemies)
            {
                Data internalData = GetInternalData<Data>();
                if(internalData.cardPlayToModify == null)
                {
                    internalData.cardPlayToModify = cardPlay;
                    internalData.amountWhenPlayStarted = base.Amount;
                }
            }
        }
        return base.BeforeCardPlayed(cardPlay);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        Data internalData = GetInternalData<Data>();
        if (cardPlay == internalData.cardPlayToModify) 
        {
            await PowerCmd.ModifyAmount(context, this, -internalData.amountWhenPlayStarted, null, null);
            internalData.cardPlayToModify = null;
            internalData.amountWhenPlayStarted = 0;
        }
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if(target != Owner)
        {
            return 1m;
        }

        if (!props.IsPoweredAttack())
        {
            return 1m;
        }

        //added
        if(!IsApplierDeal(dealer))
        {
            return 1m;
        }

        Data internalData = GetInternalData<Data>();
        if(internalData.cardPlayToModify != null && cardSource != null && cardSource != internalData.cardPlayToModify.Card)
        {
            return 1m;
        }

        if(internalData.cardPlayToModify !=null && internalData.cardPlayToModify.Card.Owner?.Creature != dealer)
        {
            return 1m;
        }
        return 1m + 0.25m * base.Amount;
    }

    // public override Task AfterModifyingDamageAmount(CardModel? cardSource)
    // {
    //     Data internalData = GetInternalData<Data>();
    //     if(internalData.cardPlayToModify != null && cardSource != null && cardSource != internalData.cardPlayToModify.Card)
    //     {
    //         return Task.CompletedTask;
    //     }
    //     Flash();
    //     return Task.CompletedTask;
    // }
}