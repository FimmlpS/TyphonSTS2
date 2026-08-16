using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Helpers;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Cards.Power;

[Pool(typeof(TyphonCardPool))]
public class WinterHunt : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName])
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HuntVar(1, false)
    ];

    public WinterHunt() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<WinterHuntPower>(choiceContext,Owner.Creature,DynamicVars[HuntVar.HuntDynamicName].BaseValue,Owner.Creature,this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[HuntVar.HuntDynamicName].UpgradeValueBy(1);
    }
}