using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Powers;

public class DimensionEscapePower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override int DisplayAmount => CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>().Count((DamageReceivedEntry e) => HappendedThisTotalTurn(e,Owner.CombatState) && e.Receiver == Owner && e.Result.UnblockedDamage > 0);

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InvokeDisplayAmountChanged();
        return base.AfterApplied(applier, cardSource);
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if(side == Owner.CombatState?.CurrentSide)
        {
            InvokeDisplayAmountChanged();
        }
        return base.BeforeSideTurnStart(choiceContext, side, participants, combatState);
    }

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        InvokeDisplayAmountChanged();
        return base.AfterCurrentHpChanged(creature, delta);
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target != Owner)
        {
            return 1m;
        }

        if (!props.IsPoweredAttack())
        {
            return 1m;
        }

        decimal mul = Math.Max(0m,1m-(DisplayAmount*0.1m));
        return mul;
    }

    private bool HappendedThisTotalTurn(CombatHistoryEntry entry, ICombatState? state)
    {
        if (state == null)
        {
            return false;
        }

        PropertyInfo prop = AccessTools.Property(typeof(CombatHistoryEntry), "RoundNumber");
        int roundNumber = prop.GetValue(entry) as int? ?? -1;

        if (roundNumber == state.RoundNumber)
        {
            return true;
        }

        return false;
    }
}