using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Godot;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Typhon.Scripts.Powers;
using BaseLib.Patches.Features;
using Typhon.Scripts.Helpers;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class Shackles : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(10,ValueProp.Move),
        new HuntVar(2)
    ];

    public Shackles() : base(1, CardType.Attack, CardRarity.Ancient, TargetType.AllEnemies)
    {
        
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<TraumaPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
            .OnlyPlayAnimOnce()
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Purple))
            .Execute(choiceContext);        
        
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingFiltered(GetPossibleTargets(true))
            .OnlyPlayAnimOnce()
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Purple))
            .Execute(choiceContext);

        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingFiltered(GetPossibleTargets(false))
            .OnlyPlayAnimOnce()
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Purple))
            .Execute(choiceContext);    
    }

    private IReadOnlyList<Creature> GetPossibleTargets(bool isWeak)
    {
        if(CombatState == null)
        {
            return [];
        }
        return CombatState.GetOpponentsOf(Owner.Creature).Where(c=>isWeak?c.HasPower<WeakPower>():c.HasPower<TraumaPower>()).ToList();
    }

    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (CombatState == null)
            {
                return false;
            }

            return CombatState.HittableEnemies.Any((Creature e) => e.Monster?.Creature.GetPower<WeakPower>()!=null || e.Monster?.Creature.GetPower<TraumaPower>()!=null);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        TyphonHelper.ApplyHuntToCard(this,1);
    }
}