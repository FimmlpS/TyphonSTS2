using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Rooms;


namespace Typhon.Scripts.Powers;

public class FlowingShadowFormPower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    int _enteredExtraRound = 0;
    bool _enterExtraFromThis = false;

    private int EnteredExtraRound
    {
        get
        {
            return _enteredExtraRound;
        }
        set
        {
            AssertMutable();
            _enteredExtraRound = value;
        }
    }

    private bool EnterExtraFromThis
    {
        get
        {
            return _enterExtraFromThis;
        }
        set
        {
            AssertMutable();
            _enterExtraFromThis = value;
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>()
    ];

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if(side == Owner.Side)
        {
            Flash();
            await PowerCmd.Apply<CollapsePower>(choiceContext,Owner,Amount,Owner,null);
        }
    }

    public override bool ShouldTakeExtraTurn(Player player)
    {
        if (player != Owner.Player || player.Creature.CombatState?.RoundNumber == EnteredExtraRound)
        {
            return false;
        }
        if(Owner.GetPower<CollapsePower>()?.Amount >= Owner.MaxHp)
        {
            EnterExtraFromThis = true;
            return true;
        }
        return base.ShouldTakeExtraTurn(player);
    }

    public override Task AfterTakingExtraTurn(Player player)
    {
        if(player != Owner.Player)
        {
            return Task.CompletedTask;
        }
        if (EnterExtraFromThis)
        {
            Flash();
            EnterExtraFromThis = false;
            EnteredExtraRound = player.Creature.CombatState.RoundNumber;
        }

        return base.AfterTakingExtraTurn(player);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        EnteredExtraRound = 0;
        EnterExtraFromThis = false;
        return base.AfterCombatEnd(room);
    }
}