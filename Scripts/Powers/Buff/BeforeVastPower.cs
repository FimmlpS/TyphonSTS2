using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Typhon.Scripts.Powers;

public class BeforeVastPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnStart(CombatSide side, ICombatState combatState)
    {
        if(side == CombatSide.Player)
        {
            PlayerChoiceContext context = new HookPlayerChoiceContext(Owner.Player,LocalContext.NetId.Value,GameActionType.Combat);
            await PowerCmd.Apply<VastPower>(context,Owner, Amount, Owner, null);
            await PowerCmd.Remove(this);
        }
    }

    
}