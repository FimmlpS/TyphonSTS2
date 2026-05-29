using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class PansocialParadoxPower : AbstractTyphonPower, IParadigmSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    private CardModel lastPlayedCard = null;
    private bool canTrigger = false;

    private int triggeredThisTurn = 0;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if(side == CombatSide.Player)
        {
            triggeredThisTurn = 0;
        }
        return base.BeforeSideTurnStart(choiceContext, side, participants, combatState);
    }

    public override Task AfterCardChangedPilesLate(CardModel card, PileType oldPileType, AbstractModel? source)
    {
        if(card.Owner.Creature == Owner)
        {
            if(oldPileType == PileType.Hand && card.Pile?.Type == PileType.Play)
            {
                lastPlayedCard = card;
                foreach(CardModel c in PileType.Hand.GetPile(lastPlayedCard.Owner).Cards)
                {
                    if(c.EnergyCost.GetAmountToSpend()>= card.EnergyCost.GetAmountToSpend())
                    {
                        canTrigger = false;
                        return Task.CompletedTask;
                    }
                }
                canTrigger = true;
            }
        }
        return base.AfterCardChangedPilesLate(card, oldPileType, source);
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if(cardPlay?.Card == lastPlayedCard && canTrigger && triggeredThisTurn==0)
        {
            PansocialCardField.TriggeringPansocial.Set(cardPlay, true);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (PansocialCardField.TriggeringPansocial.Get(cardPlay))
        {
            triggeredThisTurn++;
            await PlayerCmd.GainEnergy(1,cardPlay.Card.Owner);
            if (Deepered())
            {
                await PlayerCmd.GainEnergy(1,cardPlay.Card.Owner);
            }
        }
    }

    bool _deepered = false;

    public bool Deepered()
    {
        return _deepered;
    }

    public async Task OnParadigmDeeper()
    {
        _deepered = true;
        
    }

    public class PansocialCardField
    {
        public static SpireField<CardPlay, bool> TriggeringPansocial = new (()=>false);
    }
}