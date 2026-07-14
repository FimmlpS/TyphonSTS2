using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Godot;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class NoLongerGlory : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8,ValueProp.Move),
        new HpLossVar(2),
        new PowerVar<CollapsePower>("CollapsePower", 4)
    ];

    public NoLongerGlory() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
            .OnlyPlayAnimOnce()
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Black))
            .Execute(choiceContext);

        int collapseAmt = Owner.Creature.GetPowerAmount<CollapsePower>();
        if (collapseAmt < Owner.Creature.CurrentHp)
        {
            await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
            await PowerCmd.Apply<CollapsePower>(choiceContext,Owner.Creature,DynamicVars["CollapsePower"].BaseValue,Owner.Creature,this);
        } 
    }

    private IReadOnlyList<Creature> GetPossibleTargets()
    {
        if(CombatState == null)
        {
            return [];
        }
        return CombatState.GetOpponentsOf(Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["CollapsePower"].UpgradeValueBy(2);
    }
}