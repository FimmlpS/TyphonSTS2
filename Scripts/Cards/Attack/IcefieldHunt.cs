using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Powers;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TokenCardPool))]
public class IcefieldHunt : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6,ValueProp.Move),
        new RepeatVar(2),
        new PowerVar<VulnerablePower>(2),
        new HuntVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<TraumaPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    public IcefieldHunt() : base(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
    {
        
    }

    public static IEnumerable<IcefieldHunt> CreateSpecial(Player owner, int amount, ICombatState combatState)
    {
        List<IcefieldHunt> list = new List<IcefieldHunt>();
        for (int i = 0; i < amount; i++)
        {
            IcefieldHunt h = combatState.CreateCard<IcefieldHunt>(owner);
            list.Add(h);
        }

        return list;
    }

    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (CombatState == null)
            {
                return false;
            }

            return CombatState.HittableEnemies.Any((Creature e) => e.Monster?.Creature.GetPower<TraumaPower>()!=null);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int attackTimes = DynamicVars.Repeat.IntValue;

        if (cardPlay.Target != null)
        {
            bool hasTrauma = cardPlay.Target.HasPower<TraumaPower>();

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitCount(attackTimes)
            .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Purple))
            .OnlyPlayAnimOnce()
            .Execute(choiceContext);

            if (hasTrauma)
            {
                await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, DynamicVars.Vulnerable.BaseValue, Owner.Creature, this);
            }
        }    
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars.Vulnerable.UpgradeValueBy(1);
    }
}