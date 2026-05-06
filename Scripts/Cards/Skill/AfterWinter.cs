using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Powers;
using Typhon.Scripts.Subscribers;
using MegaCrit.Sts2.Core.Commands;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class AfterWinter : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    public AfterWinter() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int amt = 0;
        foreach(PowerModel power in Owner.Creature.Powers.ToList())
        {
            if(power is CollapsePower || power is IParadigmSubscriber)
            {
                if(power is IParadigmSubscriber)
                {
                    amt++;
                }
                await PowerCmd.Remove(power);
            }
        }
        if (amt > 0)
        {
            await CardPileCmd.Draw(choiceContext, amt, Owner);
            await PlayerCmd.GainEnergy(amt, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}