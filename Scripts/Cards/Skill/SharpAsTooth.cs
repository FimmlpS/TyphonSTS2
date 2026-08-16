using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class SharpAsTooth : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName])
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HpLossVar(1),
        new CardsVar(3),
        new HuntVar(1, false)
    ];

    public SharpAsTooth() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        
        CardPile draw = PileType.Draw.GetPile(Owner);
        int cards = DynamicVars.Cards.IntValue;
        CardPile handPile = PileType.Hand.GetPile(Owner);
        for(int i = 0; i < cards; i++)
        {
            if (handPile.Cards.Count >= CardPile.MaxCardsInHand)
            {
                return;
            }
            await CardPileCmd.ShuffleIfNecessary(choiceContext,Owner);
            CardModel drawnFirst = null;
            foreach(CardModel card in draw.Cards)
            {
                if (TyphonHelper.IsHuntCard(card))
                {
                    drawnFirst = card;
                    break;
                }
            }
            if(drawnFirst != null)
            {
                HuntField.SharpAsTooth.Set(drawnFirst, true);
                await CardPileCmd.Add(drawnFirst, draw, CardPilePosition.Top, this);
                
            }
            await CardPileCmd.Draw(choiceContext, Owner);
            if(drawnFirst != null)
            {
                HuntField.SharpAsTooth.Set(drawnFirst, false);
            }
        }
    }

    protected override void OnUpgrade()
    {
        //DynamicVars.Dexterity.UpgradeValueBy(1);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}