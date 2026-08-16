using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts.Powers;

public class WinterHuntPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner.Player && TyphonHelper.IsHuntCard(cardPlay.Card))
        {
            this.Flash();
            int amt = Math.Min(Amount, HuntField.GetHuntNumber(cardPlay.Card));
            await HuntDrawnPatch.Done(cardPlay.Card, choiceContext, amt);
        }
    }
}