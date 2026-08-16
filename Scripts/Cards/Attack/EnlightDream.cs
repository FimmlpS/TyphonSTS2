using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Godot;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Combat;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class EnlightDream : AbstractTyphonCard
{

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HuntVar(1),
        new CalculationBaseVar(5),
        new ExtraDamageVar(3),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card,_)=> {
            
            return CombatManager.Instance.History.Entries.Count(e=>e is HuntEntry && e.HappenedThisTurn(card.CombatState));
        })
    ];

    public EnlightDream() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        AttackCommand aCmd = DamageCmd.Attack(DynamicVars.CalculatedDamage)
        .FromCard(this, cardPlay)
        .Targeting(cardPlay.Target)
        .OnlyPlayAnimOnce();
        
        int colorNums = CombatManager.Instance.History.Entries.Count(e=>e is HuntEntry && e.HappenedThisTurn(CombatState));
        IReadOnlyList<Color> colors = [Colors.Red, Colors.Orange, Colors.Yellow, Colors.Green, Colors.Cyan, Colors.Blue, Colors.Purple];
        IReadOnlyList<int> enables = [3,2,4,1,5,0,6];
        for(int i = 0; i < colorNums && i < 7; i++)
        {
            NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(Owner.Creature);
            if (nCreature == null)
            {
                continue;
            }
            NCreature nCreature2 = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Target);
            if (nCreature2 == null)
            {
                continue;
            }
            Func<Creature, Node2D?> hitVfx = (c => {
                return NShivThrowVfx.Create(nCreature.VfxSpawnPosition + new Vector2(0,enables[i]*20f-60f), nCreature2.VfxSpawnPosition, colors[enables[i]]);
            });
            await Cmd.Wait(0.07f);
            cardPlay.Target.GetVfxContainer()?.AddChildSafely(hitVfx(cardPlay.Target));
        }
        await aCmd.Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }
}