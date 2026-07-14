using Godot;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Patches;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class MortalEyePower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    int drawnAmount = 0;

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (Amount <= 0 || card.Owner != base.Owner.Player)
        {
            return;
        }
        drawnAmount++;
        while (drawnAmount >= 5)
        {
            drawnAmount -= 5;
            TyphonHelper.ApplyHuntToCard(card, Amount);
            Flash();
            await HuntDrawnPatch.Done(card,choiceContext);
        }

        InvokeDisplayAmountChanged();
    }


    public string GetExtraAmountText()
    {
        return drawnAmount.ToString();
    }

    public Color GetExtraAmountColor()
    {
        return new Color(255, 255, 255);
    }
}