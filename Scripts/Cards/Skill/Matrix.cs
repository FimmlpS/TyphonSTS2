using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TokenCardPool))]
public class Matrix : AbstractTyphonCard
{
     protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HpLossVar(2)
    ];

    public Matrix() : base(0, CardType.Skill, CardRarity.Token, TargetType.AllEnemies)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        foreach(Creature creature in CombatState.GetOpponentsOf(Owner.Creature))
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext,creature,-1,Owner.Creature,this);
        }
        await Cmd.Wait(0.25f);
    }

    protected override (PileType, CardPilePosition) GetResultPileTypeAndPositionForCardPlay()
    {
        (PileType, CardPilePosition) resultPileTypeForCardPlay = base.GetResultPileTypeAndPositionForCardPlay();
        if (resultPileTypeForCardPlay.Item1 != PileType.Discard)
        {
            return resultPileTypeForCardPlay;
        }

        return (PileType.Draw, CardPilePosition.Random);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HpLoss.UpgradeValueBy(-1);
    }

    public static IEnumerable<Matrix> CreateSpecial(Player owner, int amount, ICombatState combatState)
    {
        List<Matrix> list = new List<Matrix>();
        for (int i = 0; i < amount; i++)
        {
            Matrix h = combatState.CreateCard<Matrix>(owner);
            list.Add(h);
        }

        return list;
    }
}