using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Transaction : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [

    ];

    public Transaction() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> cards = (await CardSelectCmd.FromHand(choiceContext, base.Owner, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1, IsUpgraded?2:1), null, this)).ToList();
        foreach(CardModel cardModel in cards)
        {
            await CardCmd.Exhaust(choiceContext, cardModel);
            int energy = cardModel.EnergyCost.GetAmountToSpend();
            if (energy > 0)
            {
                await CreatureCmd.Damage(choiceContext, Owner.Creature, energy, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
                await CardPileCmd.Draw(choiceContext, energy, Owner);
            }
        }
    }

}