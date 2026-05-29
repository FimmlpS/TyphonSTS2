using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Helpers;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Aurora : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromKeyword(TyphonKeywords.Alternate)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(14, ValueProp.Move)
    ];

    public Aurora() : base(4, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5);
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (CardHelper.IsAlternating(cardPlay.Card))
        {
            EnergyCost.AddThisCombat(-1);
        }
        return base.AfterCardPlayed(context, cardPlay);
    }
}