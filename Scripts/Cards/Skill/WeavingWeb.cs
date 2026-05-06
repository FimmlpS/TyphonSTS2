using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.Helpers;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class WeavingWeb : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<PlatingPower>()
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(2),
        new CalculationExtraVar(1),
        new CalculatedVar("CalculatedPlated").WithMultiplier((card,_)=>card.Owner.PlayerCombatState.AllCards.Count(c=>TyphonHelper.IsHuntCard(c)))
    ];

    public WeavingWeb() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
                         
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PlatingPower>(choiceContext,Owner.Creature,((CalculatedVar)DynamicVars["CalculatedPlated"]).Calculate(cardPlay.Target),Owner.Creature,this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2);
    }
}