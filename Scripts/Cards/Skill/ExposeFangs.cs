using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Helpers;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.HoverTips;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class ExposeFangs : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName])
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(11, ValueProp.Move),
        new HuntVar(2,false)
    ];

    public ExposeFangs() : base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        CardPile pile = PileType.Draw.GetPile(Owner);
        List<CardModel> cardsIn = pile.Cards.ToList();
        CardModel cardModel = Owner.RunState.Rng.CombatCardSelection.NextItem(cardsIn);
        if (cardModel != null)
        {
            TyphonHelper.ApplyHuntToCard(cardModel,DynamicVars[HuntVar.HuntDynamicName].IntValue);
            CardCmd.Preview(cardModel, 1.2f, CardPreviewStyle.HorizontalLayout);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
        DynamicVars[HuntVar.HuntDynamicName].UpgradeValueBy(1);
    }
}