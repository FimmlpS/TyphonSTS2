using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Powers;

public class MirrorTheoryPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override int DisplayAmount => Math.Max(0,Amount-triggeredThisTurn);

    private int triggeredThisTurn = 0;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        triggeredThisTurn = 0;
        return base.AfterApplied(applier, cardSource);
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if(side == CombatSide.Player)
        {
            triggeredThisTurn = 0;
        }
        return base.BeforeSideTurnStart(choiceContext, side, participants, combatState);
    }

    public bool triggerOnce()
    {
        if (triggeredThisTurn < Amount)
        {
            Flash();
            triggeredThisTurn++;
            return true;
        }
        return false;
    }
}