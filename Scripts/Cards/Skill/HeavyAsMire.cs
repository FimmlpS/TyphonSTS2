using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Enums;
using Typhon.Scripts.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Patches;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class HeavyAsMire : AbstractTyphonCard
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName]),
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HuntVar(1, false),
        new PowerVar<StrengthPower>("StrengthLoss", 3)
    ];

    public HeavyAsMire() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int xValue = ResolveEnergyXValue();
        CardPile drawPile = PileType.Draw.GetPile(Owner);
        foreach(CardModel card in drawPile.Cards.Take(xValue))
        {
            TyphonHelper.ApplyHuntToCard(card, DynamicVars[HuntVar.HuntDynamicName].IntValue);
            await HuntDrawnPatch.Done(card,choiceContext);
        }
        for(int i = 0; i < xValue; i++)
        {
            foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
            {
                await PowerCmd.Apply<HeavyAsMirePower>(choiceContext, hittableEnemy, base.DynamicVars["StrengthLoss"].BaseValue, base.Owner.Creature, this);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars[HuntVar.HuntDynamicName].UpgradeValueBy(1);
        DynamicVars["StrengthLoss"].UpgradeValueBy(1);
    }
}