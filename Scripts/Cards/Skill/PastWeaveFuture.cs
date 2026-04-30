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
public class PastWeaveFuture : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Improve",2)
    ];

    public PastWeaveFuture() : base(0, CardType.Skill, CardRarity.Rare, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> cards = new List<CardModel>();
        foreach(CardPlayFinishedEntry entry in CombatManager.Instance.History.CardPlaysFinished.Where(e=>e.HappenedThisTurn(CombatState) && e.CardPlay.Card.Owner == Owner))
        {
            CardModel card = entry.CardPlay.Card;
            if(CardPile.GetCards(Owner, PileType.Draw, PileType.Hand, PileType.Discard, PileType.Exhaust).Contains(card))
            {
                cards.Add(card);
            }
        }
        cards.Reverse();
        foreach(CardModel cardModel in cards)
        {
            decimal improveVal = DynamicVars["Improve"].BaseValue;
            //damage
            if (cardModel.DynamicVars.ContainsKey("CalculatedDamage"))
            {
                cardModel.DynamicVars.CalculatedDamage.BaseValue += improveVal;
            }
            else if(cardModel.DynamicVars.ContainsKey("Damage"))
            {
                cardModel.DynamicVars.Damage.BaseValue += improveVal;
            }
            else if(cardModel.DynamicVars.ContainsKey("OstyDamage"))
            {
                cardModel.DynamicVars.OstyDamage.BaseValue += improveVal;
            }
            //block
            if(cardModel.DynamicVars.ContainsKey("CalculatedBlock"))
            {
                cardModel.DynamicVars.CalculatedBlock.BaseValue += improveVal;
            }
            else if(cardModel.DynamicVars.ContainsKey("Block"))
            {
                cardModel.DynamicVars.Block.BaseValue += improveVal;
            }


            await CardPileCmd.Add(cardModel, PileType.Draw, CardPilePosition.Top);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Improve"].UpgradeValueBy(2);
    }
}