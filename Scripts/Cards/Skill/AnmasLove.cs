using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Extensions;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class AnmasLove : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new RepeatVar(3)
    ];

    public AnmasLove() : base(0, CardType.Skill, CardRarity.Rare, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int remainTimes = DynamicVars.Repeat.IntValue;
        while(remainTimes>0)
        {
            remainTimes--;
            //await PlayerCmd.LoseEnergy(1,Owner);
            //await CardPileCmd.ShuffleIfNecessary(choiceContext, Owner);
            List<CardModel> randomList = (from c in PileType.Draw.GetPile(base.Owner).Cards
                                                                                     orderby c.Rarity, c.Id
                                                                                     select c).ToList();
            CardModel card = (await CardSelectCmd.FromSimpleGrid(choiceContext, randomList.StableShuffle<CardModel>(CombatState.RunState.Rng.CombatCardSelection).Take(5).ToList(), base.Owner, new CardSelectorPrefs(base.SelectionScreenPrompt, 0, 1))).FirstOrDefault();
            if (card != null)
            {
                await CardCmd.Exhaust(choiceContext, card);
                int energyToGain = card.EnergyCost.GetAmountToSpend();
                if (energyToGain > 0)
                {
                    await PlayerCmd.GainEnergy(card.EnergyCost.GetAmountToSpend(), Owner);                    
                }
            }
            else
            {
                break;
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(2);
    }

}