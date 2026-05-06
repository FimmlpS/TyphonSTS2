using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using Typhon.Scripts.Enums;

namespace Typhon.Scripts.Cards.Power;

[Pool(typeof(TyphonCardPool))]
public class MirrorTheory : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromKeyword(TyphonKeywords.Continue),
        HoverTipFactory.FromKeyword(TyphonKeywords.Alternate)
    ];

    public MirrorTheory() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<MirrorTheoryPower>(choiceContext,Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}