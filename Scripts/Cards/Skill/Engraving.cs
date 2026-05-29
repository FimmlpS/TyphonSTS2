using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using Typhon.Scripts.Enums;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Engraving : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    public Engraving() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach(CardModel card in Owner.PlayerCombatState?.AllCards.ToList() ?? [])
        {
            if(card.Pile?.Type != PileType.Exhaust && card.Keywords.Contains(TyphonKeywords.Chase))
            {
                await CardCmd.Exhaust(choiceContext, card);
                card.EnergyCost.SetUntilPlayed(0);
            }
            else if (IsUpgraded && card.Keywords.Contains(TyphonKeywords.Chase))
            {
                card.EnergyCost.SetUntilPlayed(0);
            }
        }
    }

    protected override void OnUpgrade()
    {
        
    }
}