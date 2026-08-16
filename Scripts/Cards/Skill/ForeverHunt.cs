using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Powers;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Helpers;
using MegaCrit.Sts2.Core.Commands;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class ForeverHunt : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        //TyphonKeywords.Alternate
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<VigorPower>(),
        HoverTipFactory.FromPower<AlternateMorePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<VigorPower>(2),
        new PowerVar<AlternateMorePower>("AlternateMorePower",1)
    ];

    public ForeverHunt() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<VigorPower>(choiceContext,Owner.Creature, DynamicVars["VigorPower"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<AlternateMorePower>(choiceContext,Owner.Creature, DynamicVars["AlternateMorePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["VigorPower"].UpgradeValueBy(2);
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
    }
}