using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
    int _remainTimes = 1;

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

    private int RemainTimes
    {
        get
        {
            return _remainTimes;
        }
        set
        {
            AssertMutable();
            _remainTimes = value;
        }
    }

    public void IncreaseTimes()
    {
        RemainTimes++;
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>()
    ];

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if(side == Owner.Side)
        {
            Flash();
            await PowerCmd.Apply<CollapsePower>(choiceContext,Owner,Amount,Owner,null);
        }
    }

    public override bool ShouldTakeExtraTurn(Player player)
    {
        if (player != Owner.Player || player.Creature.CombatState?.RoundNumber == EnteredExtraRound || RemainTimes<=0)
        {
            return false;
        }
        if(Owner.GetPower<CollapsePower>()?.Amount >= Owner.CurrentHp)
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
            RemainTimes--;
        }

        return base.AfterTakingExtraTurn(player);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        EnteredExtraRound = 0;
        EnterExtraFromThis = false;
        RemainTimes = 1;
        return base.AfterCombatEnd(room);
    }
}