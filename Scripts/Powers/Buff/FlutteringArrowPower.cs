using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Cards.Attack;

namespace Typhon.Scripts.Powers;

public class FlutteringArrowPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if(Owner != dealer)
        {
            return 0m;
        }

        if(cardSource == null || !(cardSource is FlutteringWind))
        {
            return 0m;
        }

        if (!props.IsPoweredAttack_())
        {
            return 0m;
        }
        
        return Amount;
    }
}