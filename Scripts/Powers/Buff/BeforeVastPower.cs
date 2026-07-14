using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Subscribers;

namespace Typhon.Scripts.Powers;

public class BeforeVastPower : AbstractTyphonPower, IExtraAmountSubscriber
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Turns",3),
        new DynamicVar("DamageReceived",0)
    ];

    public void SetTurns(decimal turns)
    {
        AssertMutable();
        DynamicVars["Turns"].BaseValue = turns;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }
        int turns = Math.Max(1,DynamicVars["Turns"].IntValue);
        int takeDmg = (int)(DynamicVars["DamageReceived"].BaseValue/turns);
        (await PowerCmd.Apply<VastPower>(choiceContext,Owner,turns,Owner,null)).SetDamage(takeDmg);
        //清空
        DynamicVars["DamageReceived"].BaseValue=0;
        await PowerCmd.Decrement(this);
    }

    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (amount <= 0)
        {
            return 0;
        }
        if (target != Owner)
        {
            return amount;
        }
        if (!props.IsPoweredAttack())
        {
            return amount;
        }
        DynamicVars["DamageReceived"].BaseValue+=amount;
        InvokeDisplayAmountChanged();
        return 0m;
    }

    public string GetExtraAmountText()
    {
        return DynamicVars["DamageReceived"].IntValue.ToString();
    }

    public Color GetExtraAmountColor()
    {
        return new Color(135, 206, 250);
    }
}