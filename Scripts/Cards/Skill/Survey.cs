using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Survey : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Ethereal
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<CollapsePower>("CollapsePower",5)
    ];

    public Survey() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<CollapsePower>(choiceContext,Owner.Creature, DynamicVars["CollapsePower"].BaseValue, Owner.Creature, this, false);
        CollapsePower collapse = Owner.Creature.GetPower<CollapsePower>();
        if (collapse != null)
        {
            await collapse.ApplyParadigm(choiceContext,1);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CollapsePower"].UpgradeValueBy(2);
    }
}