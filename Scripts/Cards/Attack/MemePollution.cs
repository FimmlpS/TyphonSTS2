using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class MemePollution : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(4,ValueProp.Move)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    public MemePollution() : base(0,CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy){}

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        //ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (cardPlay.Target != null)
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithNoAttackerAnim()
            .WithHitVfxNode((Creature t) => NGaseousImpactVfx.Create(t, Colors.Purple))
            .Execute(choiceContext);
        }
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if(cardPlay.Card.Type != CardType.Skill || CombatState==null)
        {
            return;
        }
        if(cardPlay.Card.Owner == Owner)
        {
            if (PileType.Hand.GetPile(Owner).Cards.Contains(this))
            {
                CardModel mp = CombatState.CreateCard<MemePollution>(Owner);
                await CardPileCmd.AddGeneratedCardToCombat(mp, PileType.Hand, Owner);
                if (IsUpgraded)
                {
                    CardCmd.Upgrade(mp);
                }
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}