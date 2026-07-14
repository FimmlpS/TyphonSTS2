using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Potions;

[Pool(typeof(TyphonPotionPool))]
public class WashyTrufflePotion : AbstractTyphonPotion
{
    public override PotionRarity Rarity => PotionRarity.Rare;

    public override TargetType TargetType => TargetType.AnyPlayer;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target?.Player == null)
        {
            return;
        }
        NCombatRoom.Instance?.PlaySplashVfx(target, new Color(Colors.Green));
        await CardPileCmd.Draw(choiceContext,DynamicVars.Cards.BaseValue, target.Player);
        foreach(CardModel card in PileType.Hand.GetPile(target.Player).Cards.AsEnumerable())
        {
            if (CardHelper.CanApplyContinue(card))
            {
                CardHelper.ApplyContinueToCard(card);
            }
        }
    }
}