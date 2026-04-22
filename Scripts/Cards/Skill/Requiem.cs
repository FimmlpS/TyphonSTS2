using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Combat.History.Entries;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Requiem : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    public Requiem() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null && cardPlay.Target.Player != null)
        {
            Player player = cardPlay.Target.Player;
            List<CardModel> selected = new List<CardModel>();
            foreach(CardPlayFinishedEntry entry in CombatManager.Instance.History.CardPlaysFinished.Where(c => c.HappenedThisTurn(this.CombatState) && c.CardPlay.Card.Owner == player))
            {
                selected.Add(entry.CardPlay.Card);
            }
            
            foreach(CardModel card in await CardSelectCmd.FromSimpleGrid(choiceContext, selected, Owner, new MegaCrit.Sts2.Core.CardSelection.CardSelectorPrefs(SelectionScreenPrompt, 1)))
            {
                CardModel copy = card.CreateClone();
                //可能还是会有BUG
                copy.Owner = Owner;
                if (IsUpgraded)
                {
                    copy.EnergyCost.SetThisTurn(0);
                }
                await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, addedByPlayer: true);
            }
           
        }
    }

    protected override void OnUpgrade()
    {
        
    }
}