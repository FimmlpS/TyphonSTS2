using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Typhon.Scripts.Helpers;
using Typhon.Scripts.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Patches;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TokenCardPool))]
public class WrongTime : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        TipHelper.Static(TipHelper.HUNT,DynamicVars[HuntVar.HuntDynamicName])
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2),
        new HuntVar(2)
    ];

    public WrongTime() : base(0, CardType.Skill, CardRarity.Token, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        IEnumerable<CardModel> drawn = await CardPileCmd.Draw(choiceContext,DynamicVars.Cards.BaseValue,Owner);
        // foreach(CardModel card in drawn)
        // {
        //     TyphonHelper.ApplyHuntToCard(card, DynamicVars[HuntVar.HuntDynamicName].IntValue);
        //     await HuntDrawnPatch.Done(card,choiceContext);
        // }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
        DynamicVars[HuntVar.HuntDynamicName].UpgradeValueBy(1);
    }

    public static IEnumerable<WrongTime> CreateSpecial(Player owner, int amount, ICombatState combatState)
    {
        List<WrongTime> list = new List<WrongTime>();
        for (int i = 0; i < amount; i++)
        {
            WrongTime h = combatState.CreateCard<WrongTime>(owner);
            list.Add(h);
        }

        return list;
    }
}