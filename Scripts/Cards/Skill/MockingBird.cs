using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.CardSelection;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class MockingBird : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(6, ValueProp.Move)
    ];

    public MockingBird() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    private decimal _extraBlock;

    private decimal ExtraBlock
    {
        get
        {
            return _extraBlock;
        }
        set
        {
            AssertMutable();
            _extraBlock = value;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        CardModel cardModel = (await CardSelectCmd.FromHand(prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1), context: choiceContext, player: base.Owner, filter: null, source: this)).FirstOrDefault();
        if (cardModel != null)
        {
            decimal improveVal = default(decimal);
            if(cardModel.DynamicVars.ContainsKey("CalculatedBlock"))
            {
                improveVal = cardModel.DynamicVars.CalculatedBlock.BaseValue;
            }
            else if(cardModel.DynamicVars.ContainsKey("Block"))
            {
                improveVal = cardModel.DynamicVars.Block.BaseValue;
            }
            if (improveVal > 0)
            {
                improveVal /= 2;
            }
            DynamicVars.Block.BaseValue += improveVal;
            ExtraBlock += improveVal;

            await CardCmd.Exhaust(choiceContext, cardModel);
        }
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DynamicVars.Block.BaseValue += ExtraBlock;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}