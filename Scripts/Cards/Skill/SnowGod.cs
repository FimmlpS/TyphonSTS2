using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Helpers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class SnowGod : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(0m),
        new CalculationExtraVar(1m),
        new CalculatedVar("CalculatedHp").WithMultiplier((card,target)=>{
            if(target==null){
                return 0;
            }
            return (target.MaxHp-target.CurrentHp)/4;
        })
    ];

    public SnowGod() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Target!=null)
            await CreatureCmd.Damage(choiceContext, cardPlay.Target, ((CalculatedVar)DynamicVars["CalculatedHp"]).Calculate(cardPlay.Target), ValueProp.Unblockable|ValueProp.Unpowered, Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        // if (IsInCombat)
        // {
        //     if (CardHelper.CanApplyAlternate(this))
        //     {
        //         CardHelper.ApplyAlternateToCard(this);
        //     }
        // }
        // else
        // {
        //     AddKeyword(TyphonKeywords.Alternate);
        // }
        AddKeyword(CardKeyword.Retain);
    }
}