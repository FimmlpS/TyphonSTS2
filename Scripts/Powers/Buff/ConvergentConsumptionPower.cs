using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class ConvergentConsumptionPower
 : AbstractTyphonPower, IParadigmSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override int DisplayAmount => _deepered?2:1;

    bool _deepered = false;

    bool triggered = false;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if(side == CombatSide.Player)
        {
            triggered = false;
        }
        return base.BeforeSideTurnStart(choiceContext, side, participants, combatState);
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if(card.Owner.Creature == Owner && card.Type == CardType.Attack)
        {
            if (!triggered)
            {
                triggered = true;
                int amt = _deepered?2:1;
                await PowerCmd.Apply<StrengthPower>(choiceContext,Owner, amt, Owner, null);
            }
        }
    }

    public bool Deepered()
    {
        return _deepered;
    }

    public async Task OnParadigmDeeper()
    {
        _deepered = true;
    }
}