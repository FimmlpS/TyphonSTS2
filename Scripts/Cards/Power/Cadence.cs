using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Cards.Power;

[Pool(typeof(TyphonCardPool))]
public class Cadence : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName])
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HuntVar(1, false),
        new PowerVar<CadencePower>("CadencePower", 1)
    ];

    public Cadence() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach(CardModel card in PileType.Hand.GetPile(Owner).Cards.ToList())
        {
            TyphonHelper.ApplyHuntToCard(card,DynamicVars[HuntVar.HuntDynamicName].IntValue);
        }
        await PowerCmd.Apply<CadencePower>(choiceContext,Owner.Creature, DynamicVars["CadencePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}