using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Call : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(1)
    ];

    public Call() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardPile drawPile = PileType.Draw.GetPile(Owner);
        CardPile discardPile = PileType.Discard.GetPile(Owner);
        List<CardModel> calledCards = new List<CardModel>();
        int count = DynamicVars.Cards.IntValue;
        List<CardPlayFinishedEntry> playedCards = CombatManager.Instance.History.CardPlaysFinished.Where(c => c.CardPlay.Card.Owner == Owner).ToList();
        for(int i = playedCards.Count - 1; i >= 0; i--)
        {
            if (calledCards.Count == count)
            {
                break;
            }
            CardModel cur = playedCards[i].CardPlay.Card;
            if (drawPile.Cards.Contains(cur))
            {
                calledCards.Add(cur);
            }
            else if (discardPile.Cards.Contains(cur))
            {
                calledCards.Add(cur);
            }
        }
        foreach(CardModel card in calledCards)
        {
            card.EnergyCost.AddUntilPlayed(-1);
            await CardPileCmd.Add(card, PileType.Hand.GetPile(Owner), CardPilePosition.Bottom, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}