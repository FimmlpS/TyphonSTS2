using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class NonlinearMovementPower : AbstractTyphonPower, IParadigmSubscriber, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override int DisplayAmount => _deepered?100:50;

    bool _deepered = false;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InvokeDisplayAmountChanged();
        return base.AfterApplied(applier, cardSource);
    }

    public bool Deepered()
    {
        return _deepered;
    }

    public async Task OnParadigmDeeper()
    {
        _deepered = true;
        InvokeDisplayAmountChanged();
    }

    public string GetExtraAmountText()
    {
        return _deepered ? "100%" : "50%";
    }

    public Color GetExtraAmountColor()
    {
        return _deepered ? new Color(255, 215, 0) : new Color(135, 206, 250);
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if(dealer != Owner)
        {
            return 1m;
        }

        if (!props.IsPoweredAttack_())
        {
            return 1m;
        }

        if(target == null || cardSource == null)
        {
            return 1m;
        }

        if (cardSource.TargetType != TargetType.AnyEnemy)
        {
            return 1m;
        }

        return _deepered ? 2m : 1.5m;
    }
}