using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class SubstantialCollapsePower : AbstractTyphonPower, IParadigmSubscriber, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override int DisplayAmount => _deepered?50:25;

    bool _deepered = false;

    public bool Deepered()
    {
        return _deepered;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InvokeDisplayAmountChanged();
        return base.AfterApplied(applier, cardSource);
    }

    public string GetExtraAmountText()
    {
        return _deepered ? "50%" : "25%";
    }

    public Color GetExtraAmountColor()
    {
        return _deepered ? new Color(255, 215, 0) : new Color(135, 206, 250);
    }

    public async Task OnParadigmDeeper()
    {
        _deepered = true;
        InvokeDisplayAmountChanged();
    }
    
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target != Owner)
        {
            return 1m;
        }

        if (!props.IsPoweredAttack_())
        {
            return 1m;
        }

        if (dealer == null)
        {
            return 1m;
        }

        return _deepered ? 0.5m : 0.75m;
    }
}