using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Relics;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class TraumaPower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    private class Data
    {
        public CardPlay? cardPlayToModify;

        public int amountWhenPlayStarted;
    }

    protected override object? InitInternalData()
    {
        return new Data();
    }

    public bool IsApplierDeal(Creature? dealer)
    {
        if(dealer != Applier && Applier!=null && Applier.IsAlive)
        {
            return false;
        }
        return true;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InvokeDisplayAmountChanged();
        return base.AfterApplied(applier, cardSource);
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
                    internalData.amountWhenPlayStarted = Math.Min(4,Amount);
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
            await PowerCmd.ModifyAmount(context, this, -internalData.amountWhenPlayStarted, cardPlay.Card.Owner.Creature, cardPlay.Card);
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
        return 1m + Math.Min(GetCalcMaxAmount(),GetCalcAmount()*Amount);
    }

    public int GetPresentAmount()
    {
        if(Applier!=null && Applier.Player?.GetRelic<FireInIce>() != null)
        {
            return 40;
        }
        return 25;
    }

    public int GetPresentMaxAmount()
    {
        if(Applier!=null && Applier.Player?.GetRelic<FireInIce>() != null)
        {
            return 160;
        }
        return 100;
    }

    public decimal GetCalcAmount()
    {
        if(Applier!=null && Applier.Player?.GetRelic<FireInIce>() != null)
        {
            return 0.4m;
        }
        return 0.25m;
    }

    public decimal GetCalcMaxAmount()
    {
        if(Applier!=null && Applier.Player?.GetRelic<FireInIce>() != null)
        {
            return 1.6m;
        }
        return 1m;
    }

    public string GetExtraAmountText()
    {
        return Math.Min(GetPresentMaxAmount(), GetPresentAmount()*Amount) + "%";
    }

    public Color GetExtraAmountColor()
    {
        if (GetCalcAmount() == 40)
        {
            return new Color(255, 215, 0);
        }
        return new Color(135, 206, 250);
    }
}