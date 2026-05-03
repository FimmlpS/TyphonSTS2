using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Relics;

[Pool(typeof(TyphonRelicPool))]
public class WoodEngrave : AbstractTyphonRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override bool ShowCounter => showCounter;

    public override int DisplayAmount => hplostTimes;

    bool showCounter = false;
    int hplostTimes = 0;

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner.Creature || delta>=0)
        {
            return Task.CompletedTask;
        }
        if (!creature.CombatState?.IsLiveCombat()??true)
        {
            return Task.CompletedTask;
        }
        hplostTimes++;
        InvokeDisplayAmountChanged();
        return base.AfterCurrentHpChanged(creature, delta);
    }

    public override Task BeforeCombatStart()
    {
        showCounter = true;
        hplostTimes = 0;
        InvokeDisplayAmountChanged();
        return base.BeforeCombatStart();
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        showCounter = false;
        hplostTimes = 0;
        InvokeDisplayAmountChanged();
        return base.AfterCombatEnd(room);
    }

    public override async Task BeforeTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (side != Owner.Creature.Side)
        {
            return;
        }

        int abs = hplostTimes;
        if (abs > 0)
        {
            Flash();
            await CreatureCmd.GainBlock(Owner.Creature, abs, ValueProp.Unpowered, null);
        }
    }
}