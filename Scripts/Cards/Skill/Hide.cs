using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.Enums;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Hide : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Ethereal,
        TyphonKeywords.Chase
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(5,ValueProp.Move)
    ];

    public Hide() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature,DynamicVars.Block,cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if(cardPlay.Card.Owner != Owner)
        {
            return;
        }
        CardPile exhaust = PileType.Exhaust.GetPile(Owner);
        if (!exhaust.Cards.Contains(this))
        {
            return;
        }
        CardType cardType = default;
        int nums = 0;
        foreach(CardPlayFinishedEntry entry in CombatManager.Instance.History.CardPlaysFinished.Where(e=>e.CardPlay.Card.Owner == Owner).Reverse())
        {
            if (cardType == default)
            {
                cardType = entry.CardPlay.Card.Type;
                nums++;      
            }
            else if(cardType == entry.CardPlay.Card.Type)
            {
                nums++;
                if (nums >= 3)
                {
                    break;
                }
            }
            else
            {
                break;
            }
        }
        if (nums >= 3)
        {
            await CardPileCmd.Add(this, PileType.Hand.GetPile(Owner));
        }
    }
}