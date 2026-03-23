using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Shipping : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [

    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(1),
        new DynamicVar("Improve",2)
    ];

    public Shipping() : base(0, CardType.Skill, CardRarity.Common, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach(CardModel cardModel in await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, DynamicVars.Cards.IntValue), null, this)){
            await CardCmd.Discard(choiceContext, cardModel);
        } 
        CardPile pile = PileType.Discard.GetPile(Owner);
        List<CardModel> cards = (await CardSelectCmd.FromSimpleGrid(choiceContext, pile.Cards, Owner, new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue))).ToList();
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
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}