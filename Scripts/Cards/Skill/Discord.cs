using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Discord : AbstractTyphonCard
{
    int playTimes = 0;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()

    ];

    public Discord() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (playTimes < 6)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext,Owner.Creature, 1, Owner.Creature, this);
        }
        if (playTimes < 5)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext,Owner.Creature, 1, Owner.Creature, this);
        }
        if (playTimes < 4)
        {
            await PlayerCmd.GainEnergy(1, Owner);
        }
        if (playTimes < 3)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext,Owner.Creature, -1, Owner.Creature, this);
        }
        if (playTimes < 2)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext,Owner.Creature, -1, Owner.Creature, this);
        }
        if (playTimes < 1)
        {
            await PlayerCmd.LoseEnergy(1, Owner);
        }
        playTimes++;
        if (Pile != null)
        {
            NCard.FindOnTable(this)?.UpdateVisuals(Pile.Type, CardPreviewMode.Normal);
        }
    }

    protected override void OnUpgrade()
    {
        playTimes++;
    }

    protected override void AddExtraArgsToDescription(LocString description)
    {
        description.Add("One", playTimes>=1);
        description.Add("Two", playTimes>=2);
        description.Add("Three", playTimes>=3);
        description.Add("Four", playTimes>=4);
        description.Add("Five", playTimes>=5);
        description.Add("Six", playTimes>=6);
    }

}