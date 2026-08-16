using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class EmotionalEntityPower : AbstractTyphonPower, IParadigmSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await CreatureCmd.GainBlock(Owner, 12, ValueProp.Unpowered, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if(Deepered() && side == CombatSide.Player)
        {
            await PowerCmd.Remove(this);
            CollapsePower co = Owner.GetPower<CollapsePower>();
            if (co != null)
            {
                await co.ApplyParadigm(choiceContext, 1);
            }
        }
    }


    bool _deepered = false;

    public bool Deepered()
    {
        return _deepered;
    }

    public async Task OnParadigmDeeper()
    {
        _deepered = true;
        
    }
}