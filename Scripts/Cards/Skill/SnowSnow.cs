using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Extensions;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class SnowSnow : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        TyphonKeywords.Continue
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(15)
    ];

    public SnowSnow() : base(4, CardType.Skill, CardRarity.Rare, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool emptyTry = false;
        int remainCards = DynamicVars.Cards.IntValue;
        CardPile hand = PileType.Hand.GetPile(Owner);
        while(remainCards>0 || !emptyTry)
        {
            if (hand.Cards.Count >= 10)
            {
                List<CardModel> tmpList = new List<CardModel>(hand.Cards);
                tmpList = tmpList.StableShuffle(Owner.RunState.Rng.Shuffle);
                if (tmpList.Count > 5)
                {
                    tmpList.RemoveRange(5,tmpList.Count-5);
                }
                int maxCost = -1;
                List<CardModel> cardsToPlay = new List<CardModel>();
                for(int i = 0; i < tmpList.Count; i++)
                {
                    CardModel tmp = tmpList[i];
                    int cost = tmp.EnergyCost.GetAmountToSpend();
                    if (cost > maxCost)
                    {
                        maxCost = cost;
                        cardsToPlay.Clear();
                    }
                    if (cost == maxCost)
                    {
                        cardsToPlay.Add(tmp);
                    }
                }
                //丢弃
                foreach(CardModel c in tmpList)
                {
                    if (!cardsToPlay.Contains(c))
                    {
                        await CardCmd.Discard(choiceContext, c);
                    }
                }
                //打出
                foreach(CardModel c in cardsToPlay)
                {
                    await CardCmd.AutoPlay(choiceContext, c, null);
                }
            }
            if (remainCards == 0)
            {
                emptyTry = true;
            }
            if (remainCards > 0)
            {
                await CardPileCmd.Draw(choiceContext,Owner);
                remainCards--;
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(5);
    }

}