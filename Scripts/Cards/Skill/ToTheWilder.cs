using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class ToTheWilder : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
       new CalculationBaseVar(0m),
        new CalculationExtraVar(1m),
        new CalculatedVar("CalculatedCards").WithMultiplier(delegate(CardModel card, Creature? _)
        {
            int baseDrawn = card.IsUpgraded?3:2;
            if (card.Pile == null)
            {
                return baseDrawn;
            }
            int num = (from e in CombatManager.Instance.History.Entries.OfType<EnergySpentEntry>()
                where e.HappenedThisTurn(card.CombatState) && e.Actor.Player == card.Owner
                select e).Sum((EnergySpentEntry c) => c.Amount);
            if (card.Pile.Type == PileType.Play)
            {
                num -= card.EnergyCost.GetWithModifiers(CostModifiers.All);
            }
            return Math.Max(0, baseDrawn - num);
        })
    ];

    public ToTheWilder() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, ((CalculatedVar)base.DynamicVars["CalculatedCards"]).Calculate(cardPlay.Target), base.Owner);
    }

    protected override void OnUpgrade()
    {

    }
}