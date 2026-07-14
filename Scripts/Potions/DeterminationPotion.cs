using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Potions;

[Pool(typeof(TyphonPotionPool))]
public class DeterminationPotion : AbstractTyphonPotion
{
    public override PotionRarity Rarity => PotionRarity.Common;

    public override TargetType TargetType => TargetType.Self;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        NCombatRoom.Instance?.PlaySplashVfx(base.Owner.Creature, new Color(Colors.Blue));
        CardModel cardModel = (await CardSelectCmd.FromCombatPile(choiceContext, PileType.Exhaust.GetPile(base.Owner), base.Owner, new CardSelectorPrefs(base.SelectionScreenPrompt, 1))).FirstOrDefault();
        if (cardModel != null)
        {
            //cardModel.SetToFreeThisTurn();
            await CardPileCmd.Add(cardModel, PileType.Hand);
        }
    }
}