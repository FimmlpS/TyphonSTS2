using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class SnowSacrifice : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Continue
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7,ValueProp.Move)
    ];

    public SnowSacrifice() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
        
    }

    List<CardModel> _extraToPlays = new List<CardModel>();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        //await CreatureCmd.TriggerAnim(base.Owner.Creature, "Attack", base.Owner.Character.AttackAnimDelay);
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
            .WithNoAttackerAnim()
            .BeforeDamage(async delegate
            {
                List<Creature> enemies = base.CombatState.Enemies.Where((Creature e) => e.IsAlive).ToList();
                NCreature nCreature = NCombatRoom.Instance?.GetCreatureNode(Owner.Creature);
                NCreature nCreature2 = NCombatRoom.Instance?.GetCreatureNode(enemies.Last());
                if (nCreature2 != null && nCreature != null)
                {
                    // Vector2 vfxSpawnPosition = nCreature.VfxSpawnPosition + new Vector2(0f, -600f);
                    // NHyperbeamVfx nHyperbeamVfx = NHyperbeamVfx.Create(vfxSpawnPosition, nCreature2.VfxSpawnPosition);
                    // if (nHyperbeamVfx != null)
                    // {
                    //     NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nHyperbeamVfx);
                    //     await Cmd.Wait(0.5f);
                    // }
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

        if(cardPlay.Resources.EnergyValue < 3)
        {
            //😄真的不会有一堆BUG吗
            CardModel cardModel = CreateClone();
            cardModel.EnergyCost.SetThisCombat(cardPlay.Resources.EnergyValue + 1);
            //await CardCmd.AutoPlay(choiceContext, cardModel, null);
            _extraToPlays.Add(cardModel);
        }
        
        
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != this)
        {
            return;
        }
        while (_extraToPlays.Count > 0)
        {
            CardModel card = _extraToPlays[0];
            _extraToPlays.RemoveAt(0);
            await CardCmd.AutoPlay(choiceContext, card, null);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}