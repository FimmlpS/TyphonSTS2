using BaseLib.Utils;
using Typhon.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Typhon.Scripts.Powers;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Typhon.Scripts.Cards.Attack;

[Pool(typeof(TyphonCardPool))]
public class Nightmare : AbstractTyphonCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<VigorPower>(),
        HoverTipFactory.FromPower<TraumaPower>()
    ];

    public Nightmare()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int vigorAmt = cardPlay.Target.GetPowerAmount<VigorPower>();
        int traumaAmt = cardPlay.Target.GetPowerAmount<TraumaPower>();
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        await PowerCmd.Apply<VigorPower>(choiceContext,cardPlay.Target, vigorAmt, Owner.Creature, this);
        await PowerCmd.Apply<TraumaPower>(choiceContext,cardPlay.Target,traumaAmt,Owner.Creature,this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
    }
}