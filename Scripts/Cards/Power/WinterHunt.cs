using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Enums;

namespace Typhon.Scripts.Cards.Power;

[Pool(typeof(TyphonCardPool))]
public class WinterHunt : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Chase
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName])
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HuntVar(1, false),
        new DynamicVar("Powers",7)
    ];

    public WinterHunt() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach(CardModel card in Owner.PlayerCombatState?.AllCards.Where(c=>c.Type!=CardType.Skill)??[])
        {
            TyphonHelper.ApplyHuntToCard(card,DynamicVars[HuntVar.HuntDynamicName].IntValue);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Powers"].UpgradeValueBy(-2);
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if(power.Owner == Owner.Creature && Owner.Creature.Powers.Count >= DynamicVars["Powers"].IntValue)
        {
            CardPile exhaust = PileType.Exhaust.GetPile(Owner);
            if (!exhaust.Cards.Contains(this))
            {
                return;
            }
            await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
        }
    }
}