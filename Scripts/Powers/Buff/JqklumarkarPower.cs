using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class JqklumarkarPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if(card.Owner == Owner.Player && card.EnergyCost.GetAmountToSpend()>0 && Owner.Player.PlayerCombatState?.Energy == 0)
        {
            await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top);
            card.EnergyCost.AddUntilPlayed(-Amount);
        }
    }
}

public class OldJqklumarkarPower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    CardModel lastPlayedCard = null;

    int continueCount = 0;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if(side == Owner.CombatState?.CurrentSide)
        {
            lastPlayedCard = null;
            continueCount = 0;
            InvokeDisplayAmountChanged();
        }
        return base.BeforeSideTurnStart(choiceContext, side, participants, combatState);
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if(cardPlay.Card.Owner.Creature == Owner)
        {
            if(lastPlayedCard == null)
            {
                lastPlayedCard = cardPlay.Card;
                continueCount = 0;
            }
            else
            {
                if(lastPlayedCard.Type != cardPlay.Card.Type)
                {
                    continueCount = 0;
                }
                else
                {
                    continueCount++;
                }
                lastPlayedCard = cardPlay.Card;
            }
            Flash();
            InvokeDisplayAmountChanged();
            await CreatureCmd.GainBlock(Owner, Amount + continueCount, ValueProp.Unpowered, null);
        }
    }

    public string GetExtraAmountText()
    {
        string context = "";
        if (lastPlayedCard != null)
        {
            if(lastPlayedCard.Type == CardType.Attack)
            {
                context = "At-";
            }
            else if(lastPlayedCard.Type == CardType.Skill)
            {
                context = "Sk-";
            }
            else if(lastPlayedCard.Type == CardType.Power)
            {
                context = "Po-";
            }
            else if(lastPlayedCard.Type == CardType.Curse)
            {
                context = "Cu-";
            }
            else if(lastPlayedCard.Type == CardType.Status)
            {
                context = "St-";
            }
            else
            {
                context = "Ot-";
            }
        }
        return context + continueCount;
    }

    public Color GetExtraAmountColor()
    {
        return new Color(255, 255, 255);
    }
}