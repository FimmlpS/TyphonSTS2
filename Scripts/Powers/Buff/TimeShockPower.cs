using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Helpers;

namespace Typhon.Scripts.Powers;

public class TimeShockPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override int DisplayAmount => Math.Max(0,Amount-triggeredThisTurn);

    private int triggeredThisTurn = 0;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if(side == CombatSide.Player)
        {
            triggeredThisTurn = 0;
        }
        return base.BeforeSideTurnStart(choiceContext, side, participants, combatState);
    }

    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if(card.Owner == Owner.Player)
        {
            if (triggeredThisTurn < Amount && CardHelper.CanApplyContinue(card))
            {
                Flash();
                triggeredThisTurn++;
                CardHelper.ApplyContinueToCard(card);
            }
        }
        return base.AfterCardDrawn(choiceContext, card, fromHandDraw);
    }
}