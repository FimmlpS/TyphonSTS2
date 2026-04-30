using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Cards.Attack;
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class IcefieldSupport : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<VigorPower>(),
        HoverTipFactory.FromCard<IcefieldHunt>(this.IsUpgraded)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<VigorPower>(4)
    ];

    public IcefieldSupport() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<VigorPower>(choiceContext,Owner.Creature,DynamicVars.Power<VigorPower>().BaseValue,Owner.Creature,this);
        List<IcefieldHunt> cards = IcefieldHunt.CreateSpecial(Owner, 1, CombatState).ToList();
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
        DynamicVars.Power<VigorPower>().UpgradeValueBy(2);
    }
}