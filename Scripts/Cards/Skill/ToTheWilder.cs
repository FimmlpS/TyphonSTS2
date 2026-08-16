using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.CardSelection;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class ToTheWilder : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
        HoverTipFactory.FromKeyword(TyphonKeywords.Alternate)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [

    ];

    public ToTheWilder() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel c = (await CardSelectCmd.FromHand(choiceContext, Owner, new CardSelectorPrefs(SelectionScreenPrompt,1,1),(c)=>CardHelper.CanApplyAlternate(c),this)).FirstOrDefault();
        if (c != null)
        {
            CardPileCmd.Add(c,PileType.Hand);
            CardModel c2 = (await CardSelectCmd.FromHand(choiceContext, Owner, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt,1,1),(tmp)=>tmp.EnergyCost.GetAmountToSpend()==c.EnergyCost.GetAmountToSpend() && tmp.Type==c.Type && tmp!=c,this)).FirstOrDefault();
            if (c2 != null)
            {
                await CardCmd.Exhaust(choiceContext, c2);
                CardHelper.ApplyAlternateToCard(c);
            }
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}