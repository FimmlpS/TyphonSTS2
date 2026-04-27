using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class TriggeringInjuryPower : AbstractTyphonPower, IParadigmSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    int lastTriggerAmount = 0;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3,ValueProp.Unpowered)
    ];

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (Owner.HasPower<CollapsePower>())
        {
            await DoneDamage(Owner.GetPower<CollapsePower>());
        }
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if(power.Owner == Owner && power is CollapsePower)
        {
            await DoneDamage(power);   
        }
    }

    private async Task DoneDamage(PowerModel power)
    {
        int powerAmount = power.Amount;
        int sub = powerAmount-lastTriggerAmount;
        int damageAmount = 0;
        while (sub >= 5)
        {
            sub -= 5;
            lastTriggerAmount += 5;
            damageAmount += 1;
        }
        if(damageAmount>0){
            try
            {
                ICombatState combatState = Owner.CombatState;
                if (combatState != null && Owner.IsPlayer)
                {
                    Flash();
                    VfxCmd.PlayOnCreatureCenters(combatState.HittableEnemies, "vfx/vfx_attack_slash");
                    PlayerChoiceContext context = new HookPlayerChoiceContext(Owner.Player,LocalContext.NetId.Value,GameActionType.Combat);
                    await CreatureCmd.Damage(context, combatState.HittableEnemies, DynamicVars.Damage.BaseValue * damageAmount, DynamicVars.Damage.Props, Owner);
                }
            }
            catch
            {
                //wow
            }
        }
    }

    bool _deepered = false;

    public bool Deepered()
    {
        return _deepered;
    }

    public async Task OnParadigmDeeper()
    {
        _deepered = true;
        DynamicVars.Damage.BaseValue = 5;
    }
}