using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Models;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class SnowSacrifice : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(7),
        new ExtraDamageVar(5),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card,_)=> {
            if(card.Owner==null){
                return 0;
            }
            HashSet<ModelId> ids = new HashSet<ModelId>();
            foreach(PowerReceivedEntry entry in CombatManager.Instance.History.Entries.Where(e=>e is PowerReceivedEntry pe && pe.Actor == card.Owner.Creature)){
                ids.Add(entry.Power.Id);
            }
            return ids.Count;
        })
    ];

    public SnowSacrifice() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        //await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
            .WithNoAttackerAnim()
            .BeforeDamage(async delegate
            {
                List<Creature> enemies = base.CombatState.Enemies.Where((Creature e) => e.IsAlive).ToList();
                NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(Owner.Creature);
                NCreature nCreature2 = NCombatRoom.Instance?.GetCreatureNode(enemies.Last());
                if (nCreature2 != null && nCreature != null)
                {
                    Vector2 vfxSpawnPosition = nCreature.VfxSpawnPosition + new Vector2(0f, -600f);
                    NHyperbeamVfx nHyperbeamVfx = NHyperbeamVfx.Create(vfxSpawnPosition, nCreature2.VfxSpawnPosition);
                    if (nHyperbeamVfx != null)
                    {
                        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nHyperbeamVfx);
                        await Cmd.Wait(0.5f);
                    }
                    foreach (Creature item in enemies)
                    {
                        NHyperbeamImpactVfx nHyperbeamImpactVfx = NHyperbeamImpactVfx.Create(base.Owner.Creature, item);
                        if (nHyperbeamImpactVfx != null)
                        {
                            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nHyperbeamImpactVfx);
                        }
                    }
                }

            })
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3);
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }
}