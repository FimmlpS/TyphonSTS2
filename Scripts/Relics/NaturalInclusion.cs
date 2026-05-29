using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Relics;

[Pool(typeof(TyphonRelicPool))]
public class NaturalInclusion : AbstractTyphonRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HuntVar(1,false)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName])
    ];
    
    public override RelicRarity Rarity => RelicRarity.Common;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Creature.Side && combatState.RoundNumber <= 1)
        {
            Flash();
            CardPile pile = PileType.Draw.GetPile(Owner);
            List<CardModel> cardsIn = pile.Cards.Where(c=>c.Type==CardType.Skill).ToList();
            CardModel cardModel = Owner.RunState.Rng.CombatCardSelection.NextItem(cardsIn);
            if (cardModel != null)
            {
                TyphonHelper.ApplyHuntToCard(cardModel,DynamicVars[HuntVar.HuntDynamicName].IntValue);
                CardCmd.Preview(cardModel, 1.2f, CardPreviewStyle.HorizontalLayout);
            }
        }
    }

    public override RelicModel? GetUpgradeReplacement()
    {
        return ModelDb.Relic<ShadowOfTheIcefield>();
    }
}