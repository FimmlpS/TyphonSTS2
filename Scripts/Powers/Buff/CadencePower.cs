using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts.Powers;

public class CadencePower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner)
        {
            return 0;
        }
        if (!props.IsPoweredAttack())
        {
            return 0m;
        }
        if(cardSource == null)
        {
            return 0m;
        }
        int huntVar = HuntField.GetHuntNumber(cardSource);
        return Math.Max(0m, huntVar * Amount);
    }

    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!props.IsPoweredCardOrMonsterMoveBlock())
        {
            return 0m;
        }
        if(cardSource == null || cardSource.Owner.Creature != Owner)
        {
            return 0m;
        }
        int huntVar = HuntField.GetHuntNumber(cardSource);
        return -Math.Max(0m, huntVar * Amount);
    }
}