using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;

namespace Typhon.Scripts.Cards.Power;

[Pool(typeof(TyphonCardPool))]
public class FlowingShadowForm : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<FlowingShadowFormPower>("FlowingShadowFormPower",5)
    ];

    public FlowingShadowForm() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool hasIt = Owner.Creature.HasPower<FlowingShadowFormPower>();
        await PowerCmd.Apply<FlowingShadowFormPower>(choiceContext,Owner.Creature, DynamicVars["FlowingShadowFormPower"].BaseValue, Owner.Creature, this);
        if (hasIt)
        {
            Owner.Creature.GetPower<FlowingShadowFormPower>()?.IncreaseTimes();
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["FlowingShadowFormPower"].UpgradeValueBy(3);
    }
}