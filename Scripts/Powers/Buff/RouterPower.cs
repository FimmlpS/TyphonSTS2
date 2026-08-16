using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Powers;

public class RouterPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? source)
    {
        if (Amount <= 0)
        {
            return;
        }
        if(card.Owner.Creature == Owner && oldPileType == PileType.Exhaust && card.Pile?.Type != PileType.Exhaust)
        {
            await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
            await PowerCmd.Apply<BlockNextTurnPower>(new ThrowingPlayerChoiceContext(),Owner,Amount,Owner,null);
        }
    }
}