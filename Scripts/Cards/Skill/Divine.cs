using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Divine : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(5)
    ];

    public Divine() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Dictionary<CardType, List<CardModel>> map = new Dictionary<CardType, List<CardModel>>();
        int cards = DynamicVars.Cards.IntValue;
        CardPile drawPile = PileType.Draw.GetPile(Owner);
        for(int i = 0; i < cards; i++)
        {
            if (drawPile.Cards.Count<=i)
            {
                break;
            }
            CardModel card = drawPile.Cards[i];
            CardCmd.Preview(card,0.8f,CardPreviewStyle.HorizontalLayout);
            await Cmd.Wait(0.3f);
            if (!map.ContainsKey(card.Type))
            {
                List<CardModel> cardModels = new List<CardModel>();
                cardModels.Add(card);
                map.Add(card.Type,cardModels);
            }
            else
            {
                map.GetValueOrDefault(card.Type)?.Add(card);
            }
        }
        List<CardType> mostTypes = new List<CardType>();
        int mostAmount = 0;
        foreach(CardType type in map.Keys)
        {
            int currentAmount = map.GetValueOrDefault(type).Count;
            if(currentAmount > mostAmount)
            {
                mostAmount = currentAmount;
                mostTypes.Clear();
                mostTypes.Add(type);
            }
            else if(currentAmount == mostAmount)
            {
                mostTypes.Add(type);
            }
        }
        CardPile handPile = PileType.Hand.GetPile(Owner);
        foreach(CardType type in mostTypes)
        {
            foreach(CardModel card in map.GetValueOrDefault(type))
            {
                if (handPile.Cards.Count >= 10)
                {
                    return;
                }
                if (drawPile.Cards.Contains(card))
                {
                    await CardPileCmd.Add(card, drawPile, CardPilePosition.Top, this);
                    await CardPileCmd.Draw(choiceContext, Owner);
                }
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(2);
    }
}