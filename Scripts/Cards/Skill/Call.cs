using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Call : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DexterityPower>()
    ];

    public Call() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        PowerModel dex = Owner.Creature.GetPower<DexterityPower>();
        if (dex != null && dex.Amount!=0)
        {
            int changeAmount = 2*dex.Amount;
            await PowerCmd.ModifyAmount(choiceContext, dex, -changeAmount, Owner.Creature, this);
            if (changeAmount > 0)
            {
                int amt = changeAmount/2;
                await CardPileCmd.Draw(choiceContext, amt, Owner);
                await PlayerCmd.GainEnergy(amt,Owner);
            }
            else if (IsUpgraded)
            {
                int amt = changeAmount/(-2);
                await CardPileCmd.Draw(choiceContext, amt, Owner);
                await PlayerCmd.GainEnergy(amt,Owner);
            }
        }
    }

    protected override void OnUpgrade()
    {
        
    }
}