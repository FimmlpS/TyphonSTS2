using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class WineAndSixHoursPower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<SlumberingEssence>();

    private class Data
    {
        public int cardsPlayedThisTurn;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        GetInternalData<Data>().cardsPlayedThisTurn = CombatManager.Instance.History.CardPlaysStarted.Count((CardPlayStartedEntry e) =>  e.CardPlay.Card.Owner.Creature == base.Owner && e.HappenedThisTurn(base.CombatState));
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != base.Owner.Player)
        {
            return;
        }

        GetInternalData<Data>().cardsPlayedThisTurn++;
        if (GetInternalData<Data>().cardsPlayedThisTurn == 6)
        {
            Flash();
            for (int i = 0; i < base.Amount; i++)
            {
                CardModel card = cardPlay.Card.CreateClone();
                //CardCmd.ApplyKeyword(card,CardKeyword.Retain);
                await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner.Player);
                if(card.Enchantment == null)
                {
                    CardCmd.Enchant<SlumberingEssence>(card,1);
                }
            }
        }
        InvokeDisplayAmountChanged();
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == base.Owner.Side)
        {
            GetInternalData<Data>().cardsPlayedThisTurn = 0;
            InvokeDisplayAmountChanged();
        }

        return Task.CompletedTask;
    }

    public string GetExtraAmountText()
    {
        return GetInternalData<Data>().cardsPlayedThisTurn.ToString();
    }

    public Color GetExtraAmountColor()
    {
        return new Color(255, 255, 255);
    }
    
}