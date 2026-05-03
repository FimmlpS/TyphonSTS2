using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Combat;

namespace Typhon.Scripts.Cards.Skill;

[Pool(typeof(TyphonCardPool))]
public class Call : AbstractTyphonCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(0m),
        new CalculationExtraVar(2m),
        new CalculatedVar("CalculatedHp").WithMultiplier((card,_)=>CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>().Where(e =>e.HappenedThisTurn(card.CombatState) && e.Receiver == card.Owner.Creature && e.Result.UnblockedDamage>0).Sum(e => e.Result.UnblockedDamage))
    ];

    public Call() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Heal(Owner.Creature, (int)((CalculatedVar)DynamicVars["CalculatedHp"]).Calculate(cardPlay.Target));
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}