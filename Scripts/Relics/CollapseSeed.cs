using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.Pools;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Relics;

[Pool(typeof(TyphonRelicPool))]
public class CollapseSeed : AbstractTyphonRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HpLossVar(5)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>()
    ];
    
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Creature.Side && combatState.RoundNumber <= 1)
        {
            Flash();
            int actualLoss = Owner.Creature.MaxHp - Owner.Creature.CurrentHp;
            int amt = actualLoss / Math.Max(1,DynamicVars.HpLoss.IntValue);
            await PowerCmd.Apply<CollapsePower>(choiceContext, Owner.Creature, amt, Owner.Creature, null);
        }
    }
}