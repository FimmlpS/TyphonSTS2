using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Requiem : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new RepeatVar(2),
        new BlockVar(18,ValueProp.Move)
    ];

    public Requiem() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CollapsePower collapse = Owner.Creature.GetPower<CollapsePower>();
        if (collapse != null)
        {
            await collapse.ApplyParadigm(choiceContext,DynamicVars.Repeat.IntValue);
        }
        else
        {
            await CreatureCmd.GainBlock(Owner.Creature,DynamicVars.Block,cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(1);
        DynamicVars.Block.UpgradeValueBy(5);
    }
}