using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Patches;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class SadBlood : AbstractTyphonCard
{

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HuntVar(2),
        new HpLossVar(1)
    ];

    public SadBlood() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        await HuntDrawnPatch.Done(this,choiceContext);
    }

    protected override void OnUpgrade()
    {
        TyphonHelper.ApplyHuntToCard(this, 1);
    }
}