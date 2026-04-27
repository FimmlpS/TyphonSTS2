using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class WeavingWeb : AbstractTyphonCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DexterityPower>(),
        HoverTipFactory.FromPower<PlatingPower>()
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    public WeavingWeb() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
                         
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int dexterity = Owner.Creature.GetPowerAmount<DexterityPower>();
        int abs = Math.Abs(dexterity);
        if (IsUpgraded)
        {
            abs*=2;
        }
        if (abs > 0)
        {
            await PowerCmd.Apply<PlatingPower>(choiceContext,Owner.Creature, abs, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        
    }
}