using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class VisionaryInvitation : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<CollapsePower>(),
        TipHelper.Static(TipHelper.ENHANCE)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<CollapsePower>("CollapsePower",4),
        new CardsVar(1)
    ];

    public VisionaryInvitation() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<CollapsePower>(choiceContext,Owner.Creature, DynamicVars["CollapsePower"].BaseValue, Owner.Creature, this);
        List<CardModel> cards = CardFactory.GetDistinctForCombat(Owner, 
            from c in Owner.Character.CardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            select c, DynamicVars.Cards.IntValue, Owner.RunState.Rng.CombatCardGeneration).ToList();
        foreach(CardModel card in cards)
        {
            CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
            decimal blv = (decimal)Owner.Creature.GetPowerAmount<CollapsePower>() / (decimal)Math.Max(1,Owner.Creature.CurrentHp);
            if (blv >= 0.5m)
            {
                decimal improveVal = 2;
                //damage
                if (card.DynamicVars.ContainsKey("CalculatedDamage"))
                {
                    card.DynamicVars.CalculatedDamage.BaseValue += improveVal;
                }
                else if(card.DynamicVars.ContainsKey("Damage"))
                {
                    card.DynamicVars.Damage.BaseValue += improveVal;
                }
                else if(card.DynamicVars.ContainsKey("OstyDamage"))
                {
                    card.DynamicVars.OstyDamage.BaseValue += improveVal;
                }
                //block
                if(card.DynamicVars.ContainsKey("CalculatedBlock"))
                {
                    card.DynamicVars.CalculatedBlock.BaseValue += improveVal;
                }
                else if(card.DynamicVars.ContainsKey("Block"))
                {
                    card.DynamicVars.Block.BaseValue += improveVal;
                }
            }
            if (blv >= 1m)
            {
                CardCmd.Upgrade(card);
            }
            if (blv >= 2m)
            {
                if (card.Enchantment == null)
                {
                    CardCmd.Enchant<Glam>(card,1);
                }
            }
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}