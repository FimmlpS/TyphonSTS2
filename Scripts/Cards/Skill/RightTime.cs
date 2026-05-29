using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.HoverTips;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class RightTime : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Chase,
        CardKeyword.Retain,
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<WrongTime>(this.IsUpgraded)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(4)
    ];

    public RightTime() : base(0, CardType.Skill, CardRarity.Rare, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<WrongTime> cards = WrongTime.CreateSpecial(Owner, 1, CombatState).ToList();
        if (IsUpgraded)
        {
            foreach(CardModel card in cards)
            {
                CardCmd.Upgrade(card);
            }
        }
        IReadOnlyList<CardPileAddResult> results = await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Draw, Owner, CardPilePosition.Random);
        CardCmd.PreviewCardPileAdd(results);
    }

    protected override void OnUpgrade()
    {
        
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        CardPile exhaust = PileType.Exhaust.GetPile(Owner);
        if (!exhaust.Cards.Contains(this))
        {
            return;
        }
        if(card.Owner == Owner)
        {
            int num = CombatManager.Instance.History.Entries.Count(e => (e is CardExhaustedEntry entry) && entry.Card.Owner == Owner);
            if(num % DynamicVars.Cards.IntValue == 0)
            {
                await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
            }
        }

    }
}