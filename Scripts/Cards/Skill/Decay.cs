using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Decay : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HpLossVar(1),
        new PowerVar<StrengthPower>(1)
    ];

    public Decay() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int times = 1;
        if (IsUpgraded)
        {
            times++;
        }
        for(int i = 0; i < times; i++)
        {
            await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
            await PowerCmd.Apply<StrengthPower>(choiceContext,Owner.Creature, DynamicVars.Strength.IntValue, Owner.Creature, this);
        }

    }

    protected override void OnUpgrade()
    {

    }
}