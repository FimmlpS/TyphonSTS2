using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Typhon.Scripts.Powers;

public class MortalEyePower : AbstractTyphonPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnTrigger(Creature target, PlayerChoiceContext choiceContext)
    {
        Flash();
        Func<Creature, Node2D?> hitVfx = (t) =>
        {
            NCreature nC = NCombatRoom.Instance?.GetCreatureNode(t);
            if (nC != null)
            {
                float randomX = (float)Random.Shared.NextDouble() * 20F - 10F;
                NShivThrowVfx ns = NShivThrowVfx.Create(nC.VfxSpawnPosition + new Vector2(randomX,-600f),nC.VfxSpawnPosition,Colors.Purple);
                return ns;
            }
            return null;
        };
        target.GetVfxContainer()?.AddChildSafely(hitVfx(target));
        await CreatureCmd.Damage(choiceContext, target, Amount, ValueProp.Unpowered, Owner);
        await PowerCmd.Apply<MortalPower>(choiceContext,target,1,Owner,null);
    }
}