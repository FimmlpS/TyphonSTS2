using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Godot;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.Combat;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class ShootDown : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8m, ValueProp.Move),
        new RepeatVar(1)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Continue,
        TyphonKeywords.Chase
    ];

    public ShootDown()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Black))
            .WithHitFx("vfx/vfx_attack_slash")
            .OnlyPlayAnimOnce()
            .WithHitCount(DynamicVars.Repeat.IntValue)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Card.Owner == Owner)
        {
            if(CombatManager.Instance.History.CardPlaysFinished.Count(e => e.HappenedThisTurn(CombatState) && e.CardPlay.Card.Owner == Owner) >= DynamicVars.Repeat.IntValue)
            {
                CardPile exhaust = PileType.Exhaust.GetPile(Owner);
                if (!exhaust.Cards.Contains(this))
                {
                    return;
                }
                CardPileAddResult result = await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
                if (result.success)
                {
                    DynamicVars.Repeat.BaseValue++;
                }
            }
        }
    }
}