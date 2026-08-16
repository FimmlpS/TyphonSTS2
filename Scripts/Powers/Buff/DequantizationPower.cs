using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class DequantizationPower : AbstractTyphonPower, IParadigmSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    bool _deepered = false;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if(target != Owner)
        {
            return 0m;
        }

        if (!props.IsPoweredAttack_())
        {
            return 0m;
        }

        if(dealer != null && (dealer.HasPower<StrengthPower>()||target.HasPower<StrengthPower>()))
        {
            StrengthPower s = dealer.GetPower<StrengthPower>();
            int delAmt = 0;
            if (s?.Amount > 0)
            {
                delAmt = -s.Amount;
            }
            StrengthPower us = target.GetPower<StrengthPower>();
            if(Deepered() && us?.Amount > 0)
            {
                delAmt -= us.Amount;
            }
            return delAmt;
        }
        return 0m;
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
}