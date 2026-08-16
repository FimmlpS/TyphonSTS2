using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class CollapseTogether : AbstractTyphonCard
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<CollapsePower>("CollapsePower",5),
        new HpLossVar(2),
        new HealVar(1)
    ];

    public CollapseTogether() : base(0, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        IEnumerable<Creature> enumerable = from c in CombatState.GetTeammatesOf(base.Owner.Creature)
                                           where c != null && c.IsAlive && c.IsPlayer
                                           select c;
        foreach (Creature creature in enumerable)
        {
            await PowerCmd.Apply<CollapsePower>(choiceContext, creature, DynamicVars["CollapsePower"].BaseValue, Owner.Creature, this);
            if (creature.GetPowerAmount<CollapsePower>() < creature.CurrentHp)
            {
                await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CollapsePower"].UpgradeValueBy(2);
    }
}