using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Godot;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class FinalEliminate : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(10m, ValueProp.Move),
        new PowerVar<ConstrictPower>(5)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Continue,
        TyphonKeywords.Chase
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        //HoverTipFactory.FromKeyword(TyphonKeywords.Chase),
        HoverTipFactory.FromPower<ConstrictPower>()
    ];

    public FinalEliminate()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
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
            .Execute(choiceContext);
        await PowerCmd.Apply<ConstrictPower>(choiceContext,cardPlay.Target,DynamicVars.Power<ConstrictPower>().BaseValue,Owner.Creature,this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars.Power<ConstrictPower>().UpgradeValueBy(2);
    }

    //private CardModel? lastTriggeredCard;

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (!CombatState?.IsLiveCombat()??true)
        {
            return;
        }
        if (creature == Owner.Creature && delta<0)
        {
            CardPile exhaust = PileType.Exhaust.GetPile(Owner);
            if (!exhaust.Cards.Contains(this))
            {
                return;
            }
            await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
        }
    }

    // //CHASE
    // public override async Task AfterEnergySpent(CardModel card, int amount)
    // {
    //     if (card.Owner != Owner)
    //     {
    //         return;
    //     }
    //     CardPile exhaust = PileType.Exhaust.GetPile(Owner);
    //     if (!exhaust.Cards.Contains(this))
    //     {
    //         return;
    //     }
    //     if(amount>0 && Owner.PlayerCombatState?.Energy == 0)
    //     {
    //         if(card!=null)
    //         {
    //             lastTriggeredCard = card;
    //         }
    //         else
    //         {
    //             await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
    //         }
    //     }
    // }

    // //CHASE - 2
    // public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    // {
    //     CardPile exhaust = PileType.Exhaust.GetPile(Owner);
    //     if (!exhaust.Cards.Contains(this))
    //     {
    //         return;
    //     }
    //     if(lastTriggeredCard != null && cardPlay.Card == lastTriggeredCard)
    //     {
    //         lastTriggeredCard = null;
    //         await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
    //     }
    // }
}