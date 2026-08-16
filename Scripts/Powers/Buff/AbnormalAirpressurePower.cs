using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class AbnormalAirpressurePower
 : AbstractTyphonPower, IParadigmSubscriber, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override int DisplayAmount => _deepered?20:10;

    bool _deepered = false;

    Rng localRng = null;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InvokeDisplayAmountChanged();
        if (Owner.CombatState != null)
        {
            RunRngSet set = Owner.CombatState.RunState.Rng;
            localRng = new Rng(set.Seed);
        }
        return base.AfterApplied(applier, cardSource);
    }

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (localRng != null && Owner.IsPlayer && card.Owner == Owner.Player)
        {
            bool drawMore = localRng.NextFloat(1f) < (_deepered ? 0.20f : 0.10f);
            if (drawMore)
            {
                await CardPileCmd.Draw(choiceContext, card.Owner);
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
        InvokeDisplayAmountChanged();
    }

    public string GetExtraAmountText()
    {
        return _deepered ? "20%" : "10%";
    }

    public Color GetExtraAmountColor()
    {
        return _deepered ? new Color(255, 215, 0) : new Color(135, 206, 250);
    }


}