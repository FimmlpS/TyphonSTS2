using BaseLib.Abstracts;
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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using Typhon.Scripts.DynamicVars;
using Typhon.Scripts.Enums;
using Typhon.Scripts.Pools;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class Hunt : AbstractTyphonCard, ITranscendenceCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5,ValueProp.Move),
        new HuntVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<WeakPower>()
    ];

    public Hunt() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
        
    }

    public static IEnumerable<Hunt> CreateSpecial(Player owner, int amount, ICombatState combatState)
    {
        List<Hunt> list = new List<Hunt>();
        for (int i = 0; i < amount; i++)
        {
            Hunt h = combatState.CreateCard<Hunt>(owner);
            h.AddKeyword(TyphonKeywords.Continue);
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

            return CombatState.HittableEnemies.Any((Creature e) => e.Monster?.Creature.GetPower<WeakPower>()!=null);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int attackTimes = 1;
        
        if (cardPlay.Target != null)
        {
            WeakPower weak = cardPlay.Target.GetPower<WeakPower>();
            if (weak != null)
            {
                attackTimes++;
            }
        }

        
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
        .FromCard(this, cardPlay)
        .Targeting(cardPlay.Target)
        .WithHitCount(attackTimes)
        .WithHitVfxNode((Creature t) => NShivThrowVfx.Create(base.Owner.Creature, t, Colors.Purple))
        .OnlyPlayAnimOnce()
        .Execute(choiceContext);
    
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }

    public CardModel GetTranscendenceTransformedCard()
    {
        return ModelDb.Card<EternalHunt>();
    }
}