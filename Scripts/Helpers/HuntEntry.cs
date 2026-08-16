using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Helpers;

public class HuntEntry : CombatHistoryEntry
{
    public CardModel Card {get;}

    public int HuntCount {get;}

    public override string Description => Actor.Player.Character.Id.Entry + " hunted " + HuntCount + " from "+Card.Id.Entry;

    public HuntEntry(CardModel card, int huntCount , int roundNumber, CombatSide currentSide, CombatHistory history, IEnumerable<Player> players)
        : base(card.Owner.Creature, roundNumber, currentSide, history, players)
    {
        Card = card;
        HuntCount = huntCount;
    }
}