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
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class FutureHunter : AbstractTyphonCard
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    public FutureHunter()
        : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int xValue = ResolveEnergyXValue();
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Black))
            .WithHitFx("vfx/vfx_attack_slash")
            .OnlyPlayAnimOnce()
            .WithHitCount(xValue)
            .Execute(choiceContext);
        int totalEnergy = 0;
        while (true)
        {
            if (CombatManager.Instance.IsOverOrEnding)
            {
                return;
            }
            await CardPileCmd.ShuffleIfNecessary(choiceContext, Owner);
            CardModel cardModel = PileType.Draw.GetPile(Owner).Cards.FirstOrDefault();
            if (cardModel == null)
            {
                return;
            }
            totalEnergy += Math.Max(0,cardModel.EnergyCost.GetAmountToSpend());
            await CardPileCmd.Add(cardModel, PileType.Play);
            if (!cardModel.Owner.Creature.IsDead)
            {
                cardModel.ExhaustOnNextPlay = true;
                await CardCmd.AutoPlay(choiceContext, cardModel, null);
            }

            if (totalEnergy >= xValue)
            {
                break;
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}