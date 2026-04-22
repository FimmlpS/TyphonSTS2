using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace Typhon.Scripts.Powers;

public class BeforeVastPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
    {
        if(side == CombatSide.Player)
        {
            await PowerCmd.Apply<VastPower>(Owner, Amount, Owner, null);
            await PowerCmd.Remove(this);
        }
    }

    
}