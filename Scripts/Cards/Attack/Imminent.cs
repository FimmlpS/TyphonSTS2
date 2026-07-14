using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Godot;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.Combat;
using Typhon.Scripts.Helpers;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class Imminent : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Chase
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6,ValueProp.Move),
        new CardsVar(8)
    ];

    public Imminent() : base(0, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState)
            .OnlyPlayAnimOnce()
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Black))
            .Execute(choiceContext);

        int curLowest = int.MaxValue;
        List<Creature> targets = new List<Creature>();
        foreach(Creature target in GetPossibleTargets())
        {
            //不能为0
            if(target.CurrentHp < curLowest && target.CurrentHp>0)
            {
                targets.Clear();
                curLowest = target.CurrentHp;
                targets.Add(target);
            }
        }
        foreach(Creature target in targets)
        {
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(target)
            .OnlyPlayAnimOnce()
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Black))
            .Execute(choiceContext);
        }
    }

    private IReadOnlyList<Creature> GetPossibleTargets()
    {
        if(CombatState == null)
        {
            return [];
        }
        return CombatState.GetOpponentsOf(Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Card.Owner != Owner && cardPlay.Card.Type != CardType.Attack)
        {
            return;
        }
        if (!CardHelper.CanChase(this))
        {
            return;
        }

        if(CombatManager.Instance.History.CardPlaysFinished.Count(e=>e.CardPlay.Card.Owner==Owner && e.CardPlay.Card.Type == CardType.Attack)>=DynamicVars.Cards.IntValue)
        {
            await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));            
        }
    }
}