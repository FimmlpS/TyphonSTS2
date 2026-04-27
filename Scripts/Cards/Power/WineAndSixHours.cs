using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace Typhon.Scripts.Cards.Power;

[Pool(typeof(TyphonCardPool))]
public class WineAndSixHours : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<SlumberingEssence>();

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<WineAndSixHoursPower>("WineAndSixHoursPower",1)
    ];

    public WineAndSixHours() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<WineAndSixHoursPower>(choiceContext,Owner.Creature, DynamicVars["WineAndSixHoursPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}