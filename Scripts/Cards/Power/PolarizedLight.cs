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
public class PolarizedLight : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<AlternateMorePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<FlowingShadowFormPower>("PolarizedLightPower",1)
    ];

    public PolarizedLight() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PolarizedLightPower>(choiceContext,Owner.Creature, DynamicVars["PolarizedLightPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        //DynamicVars["PolarizedLightPower"].UpgradeValueBy(1);
        AddKeyword(CardKeyword.Innate);
    }
}