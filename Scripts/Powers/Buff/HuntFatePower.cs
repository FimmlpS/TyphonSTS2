using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace Typhon.Scripts.Powers;

public class HuntFatePower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Card.Type == CardType.Attack && cardPlay.Card.Enchantment == null && cardPlay.Card.Owner==Owner.Player)
        {
            await CreatureCmd.Heal(Owner,Amount);
            CardCmd.Enchant<Corrupted>(cardPlay.Card,1);
            CardCmd.Preview(cardPlay.Card, 0.8f);
        }
    }
}