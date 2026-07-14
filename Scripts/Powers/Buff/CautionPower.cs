using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Powers;

public class CautionPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        IReadOnlyList<Creature> hittableEnemies = CombatState.HittableEnemies;
        Creature t = Owner.Player.RunState.Rng.CombatTargets.NextItem(hittableEnemies);
        Flash();
        if (t != null)
        {
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), t, base.Amount, ValueProp.Unpowered, base.Owner, null, null);
        }
    }

    public override async Task BeforePowerAmountChanged(PowerModel power, decimal amount, Creature target, Creature? applier, CardModel? cardSource)
    {
        if (target != Owner)
        {
            return;
        }
        IReadOnlyList<Creature> hittableEnemies = CombatState.HittableEnemies;
        Creature t = Owner.Player.RunState.Rng.CombatTargets.NextItem(hittableEnemies);
        Flash();
        if (t != null)
        {
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), t, base.Amount, ValueProp.Unpowered, base.Owner, null, null);
        }
    }
}