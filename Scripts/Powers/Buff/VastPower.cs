using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class VastPower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(0,ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move)
    ];

    public void SetDamage(decimal damage)
    {
        AssertMutable();
        DynamicVars.Damage.BaseValue = damage;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner.Player)
        {
            return;
        }

        Flash();
        await CreatureCmd.Damage(choiceContext, Owner, DynamicVars.Damage, Owner);

        if (Amount > 1)
        {
            await PowerCmd.Decrement(this);
            return;
        }
        await PowerCmd.Remove(this);
    }

    public string GetExtraAmountText()
    {
        return DynamicVars.Damage.IntValue.ToString();
    }

    public Color GetExtraAmountColor()
    {
        return new Color(135, 206, 250);
    }
}