using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Relics;

[Pool(typeof(TyphonRelicPool))]
public class AmberScar : AbstractTyphonRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    bool showCounter = false;
    int hplostTimes = 0;

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner.Creature || delta>=0)
        {
            return;
        }
        int heal = 1;
        if (delta <= -2)
        {
            heal = 2;
        }
        if (!creature.IsDead)
        {
            await CreatureCmd.Heal(Owner.Creature, heal);         
        }
    }
}